using System;
using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class UserTaskStatusChangedTaskHistoryItemData : TaskHistoryItemData
    {
        public override TaskHistoryItemType Type => TaskHistoryItemType.UserTaskStatusChanged;

        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus OldStatus { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus NewStatus { get; set; }

        public string Message { get; set; }

        public bool IsAutoChange { get; set; }

        public Guid PerformerId { get; set; }

        public UserTaskStatusChangedTaskHistoryItemData()
        {

        }

        public UserTaskStatusChangedTaskHistoryItemData(
            UserTaskStatus oldStatus,
            UserTaskStatus newStatus,
            string message,
            bool isAutoChange,
            Guid performerId)
        {
            OldStatus = oldStatus;
            NewStatus = newStatus;
            Message = message;
            IsAutoChange = isAutoChange;
            PerformerId = performerId;
        }
    }
}
