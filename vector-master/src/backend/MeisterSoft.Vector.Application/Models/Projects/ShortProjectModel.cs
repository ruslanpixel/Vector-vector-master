using MeisterSoft.Vector.Domain.Entities;
using System;

namespace MeisterSoft.Vector.Application.Models.Projects
{
    //todo: выпилить
    public class ShortProjectModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public string Currency { get; set; }

        public decimal Income { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedById { get; set; }

        public Guid[] AllowedUserIds { get; set; }

        public ShortProjectModel()
        {

        }

        public ShortProjectModel(Project project, decimal income)
        {
            Id = project.Id;
            Name = project.Name;
            Code = project.Code;
            Currency = project.Currency;
            StartDate = project.StartDate;
            EndDate = project.EndDate;
            CreatedDate = project.CreatedDate.GetValueOrDefault();
            CreatedById = project.CreatedById;

            Income = income;
        }
    }
}
