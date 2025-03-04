using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Domain.Entities.MarkTaskHistory
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum TaskHistoryItemType
    {
        None, // недопустимое значение
        NameChanged,
        DescriptionChanged,
        PeriodChanged,
        UserAttached,
        UserDetached,
        UserChanged,
        UserTaskStatusChanged
    }
}
