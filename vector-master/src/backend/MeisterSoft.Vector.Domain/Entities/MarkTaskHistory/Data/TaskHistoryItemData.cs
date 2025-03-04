using Newtonsoft.Json;

namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory.Data
{
    public class TaskHistoryItemData
    {
        [JsonIgnore]
        public virtual TaskHistoryItemType Type { get; }
    }
}
