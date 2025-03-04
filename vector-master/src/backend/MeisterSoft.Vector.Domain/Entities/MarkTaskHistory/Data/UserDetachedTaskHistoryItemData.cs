using System;

namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class UserDetachedTaskHistoryItemData : TaskHistoryItemData
    {
        public override TaskHistoryItemType Type => TaskHistoryItemType.UserDetached;

        public Guid OldPerformerId { get; set; }

        public Guid UserTaskId { get; set; }

        public UserDetachedTaskHistoryItemData()
        {

        }

        public UserDetachedTaskHistoryItemData(Guid oldPerformerId, Guid userTaskId)
        {
            OldPerformerId = oldPerformerId;
            UserTaskId = userTaskId;
        }
    }
}
