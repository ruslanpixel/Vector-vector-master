using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.Models
{
    public class ProviderModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ProviderTypeOption ProviderTypeOption { get; set; }

        public bool IsDefault { get; set; }
    }
}
