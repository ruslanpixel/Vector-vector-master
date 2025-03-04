using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    //todo: убрать 
    [Obfuscation(Exclude = true)]
    public class CreateStageTaskModel
    {
        [Required]
        public Guid? StageId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }

        [Required]
        public DateTime? EndDate { get; set; }
    }
}
