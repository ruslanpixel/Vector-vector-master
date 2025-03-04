using System;

namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class UserChangedOnTaskHistoryItemData : TaskHistoryItemData
    {
        public override TaskHistoryItemType Type => TaskHistoryItemType.UserChanged;

        public Guid OldPerformerId { get; set; }

        public Guid NewPerformerId { get; set; }

        public Guid OldUserTaskId { get; set; }

        public Guid NewUserTaskId { get; set; }

        public UserChangedOnTaskHistoryItemData()
        {

        }

        public UserChangedOnTaskHistoryItemData(
            Guid oldPerformerId,
            Guid newPerformerId,
            Guid oldUserTaskId,
            Guid newUserTaskId)
        {
            OldPerformerId = oldPerformerId;
            NewPerformerId = newPerformerId;
            OldUserTaskId = oldUserTaskId;
            NewUserTaskId = newUserTaskId;
        }
    }
}
