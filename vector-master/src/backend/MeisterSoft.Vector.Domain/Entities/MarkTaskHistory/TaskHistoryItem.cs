using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;

namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory
{
    public sealed class TaskHistoryItem : Entity
    {
        private readonly static JsonSerializer _camelCaseSerializer = JsonSerializer.Create(
            new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            });

        public Guid TaskId { get; private set; }

        public DateTimeOffset Date { get; private set; }

        public TaskHistoryItemType Type { get; private set; }

        public JObject Data { get; private set; }

        private TaskHistoryItem()
        {

        }

        public TaskHistoryItem(
            Guid markTaskId,
            DateTimeOffset date,
            TaskHistoryItemData taskHistoryItemData,
            Guid createdById)
        {
            TaskId = markTaskId;
            Date = date;
            Type = taskHistoryItemData.Type;
            Data = JObject.FromObject(taskHistoryItemData, _camelCaseSerializer);
            CreatedById = createdById;
        }
    }
}
