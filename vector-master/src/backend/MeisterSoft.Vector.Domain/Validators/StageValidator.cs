using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Validators
{
    public class StageValidator
    {
        private readonly Stage _stage;

        public StageValidator(Stage stage)
        {
            _stage = stage;
        }

        public void DoesNotContainMark(Mark mark)
        {
            if (ContainsMark(mark))
            {
                throw new BadRequestException($"The Stage with StageId='{_stage.Id}' already contains " +
                    $"such a Mark with MarkId='{mark.Id}'");
            }
        }

        public void NewParrentStageBelongToCurrentProject(Stage newParentStage)
        {
            if (_stage.ProjectId != newParentStage.ProjectId)
                throw new BadRequestException("Cannot move stage to another project");
        }

        public void OldParrentStageEqualToCurrent(Stage oldParentStage)
        {
            if (_stage.ParentId != oldParentStage.Id)
                throw new BadRequestException("Invalid old parent stage id");
        }

        public void CurrentPeriodInNewParentStagePeriod(Stage newParentStage)
        {
            _stage.InParentPeriod(period: _stage.GetPeriod(), parentSelector: e => newParentStage);
        }

        private bool ContainsMark(Mark mark)
        {
            DomainAsserts.NotNull(mark);
            DomainAsserts.Included(_stage.StageMarks);

            return _stage.StageMarks
                .Where(stageMark => !stageMark.IsDeleted)
                .Select(stageMark => stageMark.MarkId)
                .Contains(mark.Id);
        }

        public void NewPeriodInProjectPeriod(Period newPeriod)
        {
            _stage.Included(e => e.Project);

            _stage.InParentPeriod(period: newPeriod, parentSelector: e => e.Project);
        }

        public void NewPeriodInParentStagePeriod(Period newPeriod)
        {
            _stage.Included(e => e.Parent);

            _stage.InParentPeriod(period: newPeriod, parentSelector: e => e.Parent);
        }

        public void NewPeriodWiderThenChildrenLargestPeriod(Period newPeriod)
        {
            _stage.WiderThenLargestChildrenPeriod(newPeriod,
                childrenSelector: s => s.Children);
        }

        public void NewPeriodWiderThenTasksLargestPeriod(Period newPeriod)
        {
            _stage.WiderThenLargestChildrenPeriod(newPeriod,
                childrenSelector: s => s.StageTasks);
        }

        public void NewPeriodWiderThenStageMarksLargestPeriod(Period newPeriod)
        {
            _stage.WiderThenLargestChildrenPeriod(newPeriod,
                childrenSelector: s => s.StageMarks);
        }
    }
}
