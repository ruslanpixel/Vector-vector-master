using MeisterSoft.Vector.Application.Models.Counterparies;
using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class ProjectPostModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string ShortName { get; set; }

        [Required]
        [MaxLength(256)]
        public string Code { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }

        [Required]
        public DateTime? EndDate { get; set; }

        [Required]
        [MaxLength(32)]
        public string Currency { get; set; }

        [Required]
        public CounterpartyModel Customer { get; set; }

        public string ContractNumber { get; set; }

        public DateTime ContractDate { get; set; }

        [Required]
        public Guid? ProjectManagerId { get; set; }

        [Required]
        public Guid[] AllowedUserIds { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "999999999999999")]
        public decimal? Income { get; set; }

        public IdModel CustomerManagerContact { get; set; }

        public IdModel[] CustomerContacts { get; set; }
    }
}
