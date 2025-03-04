using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class ProjectUser : Entity, IEntityRelation, IWithLastModified
    {
        public Guid ProjectId { get; private set; }
        public Project Project { get; private set; }

        public Guid UserId { get; private set; }

        public DateTimeOffset LastModifiedDate { get; set; }

        public Guid LastModifiedById { get; set; }

        /// <summary>
        /// For EF
        /// </summary>
        private ProjectUser()
        {

        }

        internal ProjectUser(Project project, Guid userId)
        {
            Project = project;
            ProjectId = project.Id;
        
            UserId = userId;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

        public void Recovery()
        {
            IsDeleted = false;
        }
    }
}
