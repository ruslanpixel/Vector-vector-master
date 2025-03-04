using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.ServiceTasks
{
    [Obfuscation(Exclude = true)]
    public class ServiceTaskGetModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ShortName { get; set; }

        public string Description { get; set; }

        //todo: выпилить но как то используется фронтом

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public ServiceTaskGetModel()
        {

        }

        public ServiceTaskGetModel(StageTask task)
        {
            Id = task.Id;
            Name = task.Name;
            ShortName = task.ShortName;
            Description = task.Description;
            StartDate = task.StartDate;
            EndDate = task.EndDate;
        }
    }
}
