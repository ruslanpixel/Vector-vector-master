using MeisterSoft.Vector.Domain.Entities;
using System;

namespace MeisterSoft.Vector.Domain.Projects
{
    public sealed class ProjectsService
    {
        public void SetHasImage(Project project)
        {
            project.SetHasImage();
        }

        public void UnsetHasImage(Project project)
        {
            project.UnsetHasImage();
        }

        public void SetAllowedUsers(Project project, Guid[] allowedUserIds)
        {
            project.SetAllowedUsers(allowedUserIds);
        }
    }
}
