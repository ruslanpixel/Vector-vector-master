using MeisterSoft.Vector.Application.Models.Counterparies;
using System.ComponentModel.DataAnnotations;

namespace MeisterSoft.Vector.Application.Models
{
    public class ExpensePostModel
    {
        [Required]
        [MaxLength(256)]
        public string Name { get; set; }

        [Range(typeof(decimal), "0", "999999999999999")]
        public decimal Amount { get; set; }

        public CounterpartyModel Counterparty { get; set; }
    }
}
