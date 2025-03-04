using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    [Obfuscation(Exclude = true)]
    public class UpdateMarkModel
    {
        [Required]
        [StringLength(512)]
        public string Title { get; set; }

        [Required]
        [StringLength(512)]
        public string Description { get; set; }

        [Required]
        public Guid[] TeamIds { get; set; }
    }
}
