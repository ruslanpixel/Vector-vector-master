using System;
using System.Reflection;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Models.Projects
{
    [Obfuscation(Exclude = true)]
    public class ProjectListModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ContractNumber { get; set; }

        public DateRangeModel DateRange { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedById { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public Guid? CustomerId { get; set; }

        public bool HasImage { get; set; }

        public ProjectListModel()
        {

        }

        public ProjectListModel(Project project)
        {
            Id = project.Id;
            Name = project.Name;
            ContractNumber = project.ContractNumber;
            DateRange = new DateRangeModel(project.StartDate, project.EndDate);
            CreatedDate = project.CreatedDate.GetValueOrDefault();
            CreatedById = project.CreatedById;
            CustomerId = project.CustomerId;
            HasImage = project.HasImage;
            ProjectManagerId = project.ManagerId;
        }
    }
}
