using MeisterSoft.Vector.Domain.Dtos;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Marks
{
    public sealed class MarkParameter : Entity, IWithLastModified
    {
        public Guid MarkId { get; private set; }
        public Mark Mark { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

        public string Unit { get; private set; }

        public MarkParameterType Type { get; private set; }

        public string VariableName { get; private set; }

        public bool IsEnabled { get; private set; }

        public ICollection<KeyValuePair<string, int>> AvailableValues { get; private set; }

        public DateTimeOffset LastModifiedDate { get; set; }

        public Guid LastModifiedById { get; set; }

        public ICollection<StageMarkParameterValue> StageMarkParameterValues { get; private set; }

        /// <summary>
        /// For EF
        /// </summary>
        private MarkParameter()
        {

        }

        internal MarkParameter(Mark mark, IMarkParameterDto markParameterDto,
            IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            Mark = mark;
            MarkId = mark.Id;

            SetIsEnabled(true);

            SetName(markParameterDto.Name);
            SetDescription(markParameterDto.Description);
            SetUnit(markParameterDto.Unit);
            SetVariableName(markParameterDto.VariableName);
            SetType(markParameterDto.Type, availableValues);
        }

        internal bool ChangeName(string newName)
        {
            var oldName = Name;
            SetName(newName);

            return oldName != newName;
        }

        internal bool ChangeDescription(string newDescription)
        {
            var oldDescription = Description;

            SetDescription(newDescription);

            return oldDescription != newDescription;
        }

        internal bool ChangeUnit(string newUnit)
        {
            var oldUnit = Unit;

            SetUnit(newUnit);

            return oldUnit != newUnit;
        }

        internal bool ChangeVariableName(string newVariableName)
        {
            var oldVariableName = VariableName;

            SetVariableName(newVariableName);

            return oldVariableName != newVariableName;
        }

        internal bool ChangeType(MarkParameterType newType, IEnumerable<KeyValuePair<string, int>> newAvailableValues)
        {
            var oldAvailableValues = AvailableValues;
            var oldType = Type;

            SetType(newType, newAvailableValues);

            if (oldType != newType)
                return true;
            else if (oldType == MarkParameterType.Dictionary
                && DictionaryEquals(oldAvailableValues, newAvailableValues) == false)
                return true;

            return false;
        }

        internal void Delete()
        {
            IsDeleted = true;
        }

        internal MarkParameterAvailableValuesDictionary GetAvailableValues()
        {
            return new MarkParameterAvailableValuesDictionary(AvailableValues);
        }

        internal void ChangeIsEnabled(bool newIsEnabled)
        {
            SetIsEnabled(newIsEnabled);
        }

        private void SetIsEnabled(bool newIsEnabled)
        {
            IsEnabled = newIsEnabled;
        }

        private void SetName(string newName)
        {
            Name = newName;
        }

        private void SetDescription(string newDescription)
        {
            Description = newDescription;
        }

        private void SetUnit(string newUnit)
        {
            Unit = newUnit;
        }

        private void SetVariableName(string newVariableName)
        {
            VariableName = newVariableName;
        }

        private void SetType(MarkParameterType newType, IEnumerable<KeyValuePair<string, int>> availableValues)
        {
            switch (newType)
            {
                case MarkParameterType.Number:
                    {
                        this.Validate().NewAvailableValuesNull(availableValues);

                        AvailableValues = null;

                        break;
                    }
                case MarkParameterType.Dictionary:
                    {
                        this.Validate().NewAvailableValuesNotNull(availableValues);
                        this.Validate().NewAvailableValuesNotEmpty(availableValues);

                        AvailableValues = new MarkParameterAvailableValuesDictionary(availableValues)
                            .GetKeyValuePairs();

                        break;
                    }
            }

            Type = newType;
        }

        private static bool DictionaryEquals(
            IEnumerable<KeyValuePair<string, int>> oldAvailableValues,
            IEnumerable<KeyValuePair<string, int>> newAvailableValues)
        {
            if (oldAvailableValues.Count() != newAvailableValues.Count())
                return false;

            return !oldAvailableValues
                .OrderBy(kvp => kvp.Key)
                .Zip(
                    newAvailableValues.OrderBy(kvp => kvp.Key),
                    (kvp1, kvp2) => kvp1.Key != kvp2.Key || kvp1.Value != kvp2.Value)
                .Any(b => b);
        }
    }
}
