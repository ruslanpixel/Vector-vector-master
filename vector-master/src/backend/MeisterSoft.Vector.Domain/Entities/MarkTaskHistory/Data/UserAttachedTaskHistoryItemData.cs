using System;

namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class UserAttachedTaskHistoryItemData : TaskHistoryItemData
    {
        public override TaskHistoryItemType Type => TaskHistoryItemType.UserAttached;

        public Guid NewPerformerId { get; set; }

        public Guid UserTaskId { get; set; }

        public UserAttachedTaskHistoryItemData()
        {

        }

        public UserAttachedTaskHistoryItemData(Guid newPerformerId, Guid userTaskId)
        {
            NewPerformerId = newPerformerId;
            UserTaskId = userTaskId;
        }
    }
}
