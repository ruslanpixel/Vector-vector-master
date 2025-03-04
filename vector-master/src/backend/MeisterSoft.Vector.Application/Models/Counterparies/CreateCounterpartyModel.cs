using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MeisterSoft.Vector.Application.Models.Counterparies
{
    public class CreateCounterpartyModel
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public LegalStatus LegalStatus { get; set; }

        public string Description { get; set; }

        public string FullName { get; set; }

        public string TaxpayerNumber { get; set; }

        public string IndustrialEnterprisesClassifier { get; set; }
    }
}
