using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Marks
{
    public class CreateMarkModel
    {
        [Required]
        public Guid? FolderId { get; set; }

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
