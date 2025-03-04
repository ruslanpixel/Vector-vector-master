using MeisterSoft.Vector.Domain.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Counterparies
{
    //todo: сделать CounterpartyIdModel и после этого сделать все модификаторы get only
    [Obfuscation(Exclude = true)]
    public class CounterpartyModel
    {
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public LegalStatus LegalStatus { get; set; }

        public string Description { get; set; }

        public string FullName { get; set; }

        /// <summary>
        /// ИНН
        /// </summary>
        public string TaxpayerNumber { get; set; }

        /// <summary>
        /// КПП
        /// </summary>
        public string IndustrialEnterprisesClassifier { get; set; }

        public bool HasImage { get; set; }

        public CounterpartyModel()
        {

        }

        public CounterpartyModel(Counterparty counterparty)
        {
            Id = counterparty.Id;
            IsDeleted = counterparty.IsDeleted;
            LegalStatus = counterparty.LegalStatus;
            Description = counterparty.Description;
            FullName = counterparty.FullName;
            TaxpayerNumber = counterparty.TaxpayerNumber;
            IndustrialEnterprisesClassifier = counterparty.IndustrialEnterprisesClassifier;
            HasImage = counterparty.HasImage;
        }
    }
}
