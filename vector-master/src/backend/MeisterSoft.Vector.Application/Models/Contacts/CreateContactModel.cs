using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models.Contacts
{
    public class CreateContactModel
    {
        [Required]
        public Guid? CounterpartyId { get; set; }

        [Required]
        public string FullName { get; set; }

        public string Position { get; set; }

        public string WorkPhone { get; set; }

        public string MobilePhone { get; set; }

        public string Email { get; set; }
    }
}
