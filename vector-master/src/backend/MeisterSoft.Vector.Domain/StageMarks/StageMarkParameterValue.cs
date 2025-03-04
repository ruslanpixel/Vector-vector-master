using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Marks;
using System;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkParameterValue : Entity, IEntityRelation
    {
        public Guid StageMarkId { get; private set; }
        public StageMark StageMark { get; private set; }

        public Guid MarkParameterId { get; private set; }
        public MarkParameter MarkParameter { get; private set; }

        public int? Value { get; private set; }

        /// <summary>
        /// For EF
        /// </summary>
        private StageMarkParameterValue()
        {

        }

        public StageMarkParameterValue(StageMark stageMark, Guid markParameterId)
        {
            StageMark = stageMark;
            StageMarkId = stageMark.Id;

            MarkParameterId = markParameterId;

            Value = null;
        }

        public void UpdateValue(int? value)
        {
            Value = value;
        }

        public void ResetValue()
        {
            Value = null;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

        public void Recovery()
        {
            IsDeleted = false;
        }
    }
}
