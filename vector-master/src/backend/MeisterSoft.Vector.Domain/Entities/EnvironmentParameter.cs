using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public class EnvironmentParameter : Entity
    {
        [Required]
        public string Key { get; set; }

        public string Value { get; set; }
    }
}
