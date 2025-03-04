using System;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class IncomePostModel
    {
        public string Number { get; set; }

        public DateTime Date { get; set; }

        public decimal Prepayment { get; set; }

        [Required]
        [MaxLength(256)]
        public string Name { get; set; }

        [Range(typeof(decimal), "0", "999999999999999")]
        public decimal Amount { get; set; }
    }
}
