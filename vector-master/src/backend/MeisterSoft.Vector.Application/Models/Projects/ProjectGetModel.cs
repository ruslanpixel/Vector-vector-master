using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Linq;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class ProjectGetModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ShortName { get; set; }

        public string Code { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Currency { get; set; }

        public CounterpartyModel Customer { get; set; }

        public string ContractNumber { get; set; }

        public DateTime ContractDate { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public Guid[] AllowedUserIds { get; set; }

        public decimal Income { get; set; }

        public ContactModel CustomerManagerContact { get; set; }

        public ContactModel[] CustomerContacts { get; set; }

        /// <summary>
        /// Допустимые даты изменения диапозона выполнения проекта
        /// </summary>
        public DateRangeModel AvailableDateRange { get; set; }

        public Guid CreatedById { get; set; }

        public DateTime CreatedDate { get; set; }

        public ProjectGetModel()
        {

        }

        //todo: оставить только project 
        public ProjectGetModel(ShortProjectModel shortProjectModel, Project project, DateRangeModel availableDateRange)
        {
            Id = shortProjectModel.Id;
            Name = shortProjectModel.Name;
            ShortName = project.ShortName;
            Code = shortProjectModel.Code;
            Currency = shortProjectModel.Currency;
            StartDate = shortProjectModel.StartDate;
            EndDate = shortProjectModel.EndDate;
            CreatedDate = shortProjectModel.CreatedDate;
            Income = shortProjectModel.Income;

            if (project.Customer != null)
                Customer = new CounterpartyModel(project.Customer);

            ContractNumber = project.ContractNumber;
            ContractDate = project.ContractDate;

            if (project.CustomerManagerContact != null)
                CustomerManagerContact = new ContactModel(project.CustomerManagerContact);

            if (project.CustomerContacts != null)
            {
                CustomerContacts = project.CustomerContacts
                    .Where(s => !s.IsDeleted)
                    .Where(s => s.Contact != null) //todo: null может быть при создании проекта, в последствии добавлять
                    .Select(s => s.Contact)
                    .Select(c => new ContactModel(c))
                    .ToArray();
            }

            CreatedById = project.CreatedById;

            AvailableDateRange = availableDateRange;

            ProjectManagerId = project.ManagerId;

            AllowedUserIds = project.AllowedUsers
                .Where(allowedUser => !allowedUser.IsDeleted)
                .Select(allowedUser => allowedUser.UserId)
                .ToArray();
        }
    }
}
