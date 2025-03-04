using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Application.Models.Counterparies;
using System.Collections.Generic;
using System;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class Counterparty : Entity
    {
        public LegalStatus LegalStatus { get; private set; }

        public string Description { get; private set; }

        public string FullName { get; private set; }

        /// <summary>
        /// ИНН
        /// </summary>
        public string TaxpayerNumber { get; private set; }

        /// <summary>
        /// КПП
        /// </summary>
        public string IndustrialEnterprisesClassifier { get; private set; }

        public ICollection<Contact> Contacts { get; private set; }

        public bool HasImage { get; private set; }

        public Counterparty()
        {

        }

        public Counterparty(
            Guid id,
            LegalStatus legalStatus,
            string description,
            string fullName,
            string taxpayerNumber,
            string industrialEnterprisesClassifier,
            bool isDeleted)
        {
            Id = id;
            LegalStatus = legalStatus;
            Description = description;
            FullName = fullName;
            TaxpayerNumber = taxpayerNumber;
            IndustrialEnterprisesClassifier = industrialEnterprisesClassifier;
            IsDeleted = isDeleted;

            Contacts = new List<Contact>();
        }

        public void UnsetHasImage()
        {
            HasImage = false;
        }

        public void SetHasImage()
        {
            HasImage = true;
        }

        public void Update(
            LegalStatus legalStatus,
            string description,
            string fullName,
            string taxpayerNumber,
            string industrialEnterprisesClassifier,
            bool isDeleted)
        {
            LegalStatus = legalStatus;
            Description = description;
            FullName = fullName;
            TaxpayerNumber = taxpayerNumber;
            IndustrialEnterprisesClassifier = industrialEnterprisesClassifier;
            IsDeleted = isDeleted;
        }
    }
}
