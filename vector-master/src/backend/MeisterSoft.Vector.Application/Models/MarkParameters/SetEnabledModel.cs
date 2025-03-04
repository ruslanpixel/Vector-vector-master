using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MeisterSoft.Vector.Application.Models.MarkParameters
{
    public class SetEnabledModel
    {
        [Required]
        public bool? IsEnabled { get; set; }

        [Required]
        public Guid? MarkId { get; set; }
    }
}
