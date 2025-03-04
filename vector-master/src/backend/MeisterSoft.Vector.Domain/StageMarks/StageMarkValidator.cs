using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Validators;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Domain.StageMarks
{
    public sealed class StageMarkValidator
    {
        private readonly StageMark _stageMark;

        public StageMarkValidator(StageMark stageMark)
        {
            _stageMark = stageMark;
        }

        public void NotHasTasks()
        {
            if (HasTasks())
                throw new BadRequestException("StageMark has MarkTasks");
        }

        public void TemplateTaskBelongCurrentMark(TemplateTask templateTask)
        {
            if (templateTask.MarkId != _stageMark.MarkId)
                throw new BadRequestException("Cannot add a Task from a template from another Mark");
        }

        public void DoesNotContainTaskBasedTemplateTask(TemplateTask templateTask)
        {
            if (HasTaskBasedTemplate(templateTask.Id))
                throw new BadRequestException("StageTask already contains task based on template");
        }

        private bool HasTasks()
        {
            DomainAsserts.Included(_stageMark.StageTasks);

            return _stageMark.StageTasks
                .Where(st => !st.IsDeleted)
                .Any();
        }

        private bool HasTaskBasedTemplate(Guid templateTaskId)
        {
            DomainAsserts.Included(_stageMark.StageTasks);

            return _stageMark.StageTasks
                .Where(st => !st.IsDeleted)
                .Any(st => st.TemplateTaskId == templateTaskId);
        }

        public void NewPeriodInStagePeriod(Period newPeriod)
        {
            _stageMark.Included(e => e.Stage);

            _stageMark.InParentPeriod(period: newPeriod, parentSelector: e => e.Stage);
        }

        public void NewPeriodWiderThenAggregateMarkTasksPeriod(Period newPeriod)
        {
            _stageMark.WiderThenLargestChildrenPeriod(newPeriod,
                childrenSelector: s => s.StageTasks);
        }

        public void IsUniqueName(string name)
        {
            if (HasTaskWithSameName(name))
                throw new BadRequestException("Task with same name already exists!");
        }

        private bool HasTaskWithSameName(string name)
        {
            _stageMark.Included(e => e.StageTasks);

            return _stageMark.StageTasks
                .Where(task => task.IsDeleted == false)
                .Any(task => task.Name == name);
        }
    }
}
