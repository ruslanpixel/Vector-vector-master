using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace MeisterSoft.Vector.Domain.Marks
{
    public class MarkValidator
    {
        public const string ValidCharaptersInFormulaAsRegex = @"A-Za-z\d\(\)\s\+\-\*\/\^\.";

        public const string MarkParameterNameAlreadyExits =
            "MarkParameter Name already exits by this Mark";

        public const string MarkParameterVariableNameAlreadyExits =
            "MarkParameter VariableName already exits by this Mark";

        public const string InvalidFormula = "Invalid formula";

        public const string IsNotPartMarkMessage = "Cannot perform this action with PartMark";

        private readonly Mark _mark;

        public MarkValidator(Mark mark)
        {
            _mark = mark;
        }

        public void NotHasTasks()
        {
            if (HasTemplateTasks())
                throw new BadRequestException("Mark/PartMark has TaemplateTasks");
        }

        public void NotHasStageMarks()
        {
            if (HasStageMarks())
                throw new BadRequestException("Mark/PartMark has StageMarks");
        }

        public void NotHasPartMarks()
        {
            if (HasPartMarks())
                throw new BadRequestException("Mark has PartMarks");
        }

        public void NumberOfPartsNotEqualToMaxParts()
        {
            var noDeletedPartMarks = _mark.PartMarks
                .Where(pm => !pm.IsDeleted)
                .ToArray();

            if (noDeletedPartMarks.Count() == Mark.MaxParts)
                throw new BadRequestException($"Mark has max ({Mark.MaxParts}) of parts");
        }

        public void IsNotPartMark()
        {
            if (IsPartMark())
                throw new BadRequestException(IsNotPartMarkMessage);
        }

        public void MarkParameterNameIsUnique(string name)
        {
            MarkParameterNameIsUniquePrivate(name, markParameter => true);
        }

        public void MarkParameterNameIsUnique(Guid markParameterId, string name)
        {
            MarkParameterNameIsUniquePrivate(name, markParameter => markParameter.Id != markParameterId);
        }

        public void MarkParameterVariableNameIsUnique(string variableName)
        {
            MarkParameterVariableNameIsUniquePrivate(variableName, markParameter => true);
        }

        public void MarkParameterVariableNameIsUnique(Guid markParameterId, string variableName)
        {
            MarkParameterVariableNameIsUniquePrivate(variableName,
                markParameter => markParameter.Id != markParameterId);
        }

        public void IsValidFormula(string formula)
        {
            DomainAsserts.NotNull(formula);

            if (Regex.IsMatch(formula, $@"^[{ValidCharaptersInFormulaAsRegex}]+$") == false)
                throw new BadRequestException(InvalidFormula);
        }

        private void MarkParameterNameIsUniquePrivate(string name, Func<MarkParameter, bool> func)
        {
            var alreadyExists = _mark.MarkParameters
                .Where(func)
                .Any(markParameter => markParameter.Name.Equals(name));

            if (alreadyExists)
                throw new BadRequestException(MarkParameterNameAlreadyExits);
        }

        private void MarkParameterVariableNameIsUniquePrivate(string variableName, Func<MarkParameter, bool> func)
        {
            var alreadyExists = _mark.MarkParameters
                .Where(func)
                .Any(markParameter => markParameter.VariableName
                .Equals(variableName, StringComparison.InvariantCultureIgnoreCase));

            if (alreadyExists)
                throw new BadRequestException(MarkParameterVariableNameAlreadyExits);
        }

        private bool HasTemplateTasks()
        {
            return _mark.TemplateTasks
                .Where(templateTask => !templateTask.IsDeleted)
                .Any();
        }

        private bool HasStageMarks()
        {
            return _mark.StageMarks
                .Where(stageMark => !stageMark.IsDeleted)
                .Any();
        }

        private bool HasPartMarks()
        {
            return _mark.PartMarks
                .Where(partMarks => !partMarks.IsDeleted)
                .Any();
        }

        private bool IsPartMark()
        {
            return _mark.ParentMarkId != null;
        }
    }
}
