using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data;
using Newtonsoft.Json.Linq;
using System;

namespace MeisterSoft.Vector.Application.Models.Tasks
{
    public class TaskHistoryItemModel
    {
        public Guid CreatedById { get; set; }

        public DateTimeOffset Date { get; set; }

        public TaskHistoryItemType Type { get; set; }

        public JObject Data { get; set; }

        public TaskHistoryItemModel()
        {

        }

        public TaskHistoryItemModel(TaskHistoryItem item)
        {
            CreatedById = item.CreatedById;
            Date = item.Date;
            Type = item.Type;
            Data = item.Data;
        }

        public TData GetData<TData>() where TData : TaskHistoryItemData
        {
            return Data.ToObject<TData>();
        }
    }
}
