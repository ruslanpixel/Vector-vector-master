using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.TemplateTasks
{
    [Obfuscation(Exclude = true)]
    public class TemplateTaskModel
    {
        public Guid Id { get; set; }

        public Guid MarkId { get; set; }

        public string Name { get; set; }

        public decimal CompletionPercentage { get; set; }

        public decimal ManHours { get; set; }

        public TemplateTaskModel()
        {

        }

        public TemplateTaskModel(TemplateTask templateTask)
        {
            Id = templateTask.Id;
            MarkId = templateTask.MarkId;
            Name = templateTask.Name;
            CompletionPercentage = templateTask.CompletionPercentage;
            ManHours = templateTask.ManHours;
        }
    }
}
