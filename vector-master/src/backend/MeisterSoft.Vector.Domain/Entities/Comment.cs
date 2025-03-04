using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    //todo: rename to UserTaskDayComment
    public sealed class Comment : Entity
    {
        [Obsolete]
        public DateTime Date { get; private set; }

        [Obsolete]
        public Guid CreatedForId { get; private set; }

        [Obsolete]
        public Guid TaskId { get; private set; }
        [Obsolete]
        public StageTask Task { get; private set; }

        public string Text { get; private set; }

        public Guid? UserTaskRelationId { get; private set; }
        public UserTaskRelation UserTaskRelation { get; private set; }

        private Comment()
        {

        }

        public Comment(DateTime date, Guid createdForId, Guid taskId, string text)
        {
            Date = date;
            CreatedForId = createdForId;
            TaskId = taskId;
            Text = text;
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
