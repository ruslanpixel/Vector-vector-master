using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class IdModel
    {
        [Required]
        public Guid? Id { get; set; }
    }
}
