using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class LoginModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public Guid? ProviderId { get; set; }
    }
}
