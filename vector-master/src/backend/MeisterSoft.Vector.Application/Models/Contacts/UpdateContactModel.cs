using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;

namespace MeisterSoft.Vector.Application.Models.Contacts
{
    [Obfuscation(Exclude = true)]
    public class UpdateContactModel
    {
        [Required]
        public string FullName { get; set; }

        public string Position { get; set; }

        public string WorkPhone { get; set; }

        public string MobilePhone { get; set; }

        public string Email { get; set; }
    }
}
