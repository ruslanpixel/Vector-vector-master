using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class TaskModel
    {
        public Guid Id { get; set; }

        public IEnumerable<Guid> UserIds { get; set; } //todo: откуда НЕ используется

        public Guid? StageId { get; set; }

        public Guid? StageMarkId { get; set; }

        public bool IsService { get; set; } //todo: убрать

        public string ShortName { get; set; } //todo: убрать

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public Guid? TemplateTaskId { get; set; }

        public Guid? UserTaskId { get; set; }

        public TaskModel()
        {

        }

        public TaskModel(StageTask task, Guid? userTaskId = null)
        {
            Id = task.Id;
            StageId = task.StageId;
            StageMarkId = task.StageMarkId;
            IsService = task.IsServiceTask();
            ShortName = task.ShortName;
            Name = task.Name;
            Description = task.Description;
            StartDate = task.StartDate;
            EndDate = task.EndDate;
            TemplateTaskId = task.TemplateTaskId;
            UserTaskId = userTaskId;
        }
    }
}
