using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.ServiceTasks
{
    public class ServiceTaskPostModel
    {
        [Required]
        [MinLength(1)]
        [MaxLength(32)]
        public string Name { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(2)]
        public string ShortName { get; set; }

        [MaxLength(256)]
        public string Description { get; set; }
    }
}
