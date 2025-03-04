using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Marks
{
    public class TemplateTask : Entity
    {
        public Guid MarkId { get; private set; }
        public Mark Mark { get; private set; }

        public string Name { get; private set; }

        public decimal CompletionPercentage { get; private set; }

        public decimal ManHours { get; private set; }

        protected TemplateTask()
        {

        }

        public TemplateTask(Guid markId, Mark mark, string name, decimal completionPercentage, decimal manHours)
        {
            MarkId = markId;
            Mark = mark;

            SetName(name);
            SetCompletionPercentage(completionPercentage);
            SetManHours(manHours);
        }

        public void SetName(string name)
        {
            DomainAsserts.NotNull(name);

            Name = name;
        }

        public void SetCompletionPercentage(decimal completionPercentage)
        {
            CompletionPercentage = completionPercentage;
        }

        public void SetManHours(decimal manHours)
        {
            ManHours = manHours;
        }

        public void Delete()
        {
            //todo: добавить условие когда нельзя удалять

            IsDeleted = true;
        }
    }
}
