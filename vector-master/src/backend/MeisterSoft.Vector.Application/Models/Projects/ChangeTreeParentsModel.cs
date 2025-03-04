using Newtonsoft.Json.Linq;
using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Projects
{
    public class ChangeStagesTreeParentsModel
    {
        [Required]
        public Guid? ProjectId { get; set; }

        [Required]
        public ParentMoveModel[] ParentMoves { get; set; }

        [Required]
        public JToken Tree { get; set; }
    }
}
