using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Projects
{
    public class ParentMoveModel
    {
        [Required]
        public Guid? StageId { get; set; }

        public Guid? OldParentStageId { get; set; }

        public Guid? NewParentStageId { get; set; }
    }
}
