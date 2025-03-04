using System.Reflection;
using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.Models.UserTasks
{
    [Obfuscation(Exclude = true)]
    public class UserTaskStatusModel
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public UserTaskStatus Status { get; set; }
    }
}
