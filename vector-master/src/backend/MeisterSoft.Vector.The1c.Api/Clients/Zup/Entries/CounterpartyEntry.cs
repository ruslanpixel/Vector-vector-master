using System;
using System.Runtime.Serialization;

namespace MeisterSoft.Vector.The1c.Api
{
    public class CounterpartyEntry
    {
        [DataMember(Name = "Predefined")]
        public string Predefined { get; set; }

        [DataMember(Name = "Ref_Key")]
        public Guid Id { get; set; }

        [DataMember(Name = "PredefinedDataName")]
        public string PredefinedDataName { get; set; }

        [DataMember(Name = "ЮридическоеФизическоеЛицо")]
        public string LegalStatus { get; set; }

        [DataMember(Name = "Description")]
        public string Description { get; set; }

        [DataMember(Name = "DeletionMark")]
        public bool IsDeleted { get; set; }

        [DataMember(Name = "DataVersion")]
        public string DataVersion { get; set; }

        [DataMember(Name = "ДополнительныеРеквизиты")]
        public string AdditionalDetails { get; set; }

        [DataMember(Name = "КодПоОКП")]
        public string OkpoCode { get; set; }

        [DataMember(Name = "НаименованиеПолное")]
        public string FullName { get; set; }

        [DataMember(Name = "ИНН")]
        public string TaxpayerNumber { get; set; }

        [DataMember(Name = "КПП")]
        public string IndustrialEnterprisesClassifier { get; set; }
    }
}
