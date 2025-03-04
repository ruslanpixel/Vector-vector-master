using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Validators
{
    public class ProjectValidator
    {
        private readonly Project _project;

        public ProjectValidator(Project project)
        {
            _project = project;
        }

        public void NewProjectPeriodWiderThenStagesLargestPeriod(Period newPeriod)
        {
            _project.WiderThenLargestChildrenPeriod(newPeriod,
                childrenSelector: s => s.Stages,
                condition: stage => stage.IsRootStage() == false);
        }

        public void ProjectManagerContainsInAllowedUsers(Guid projectManagerId, IEnumerable<Guid> allowedUserIds)
        {
            if (allowedUserIds.Contains(projectManagerId) == false)
                throw new BadRequestException("ProjectManager must contains in AllowedUsers");
        }
    }
}
