using MeisterSoft.Vector.Application.Models.Counterparies;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class ExpensePutModel
    {
        [Required]
        [MaxLength(256)]
        public string Name { get; set; }

        [Range(typeof(decimal), "0", "999999999999999")]
        public decimal Amount { get; set; }

        public CounterpartyModel Counterparty { get; set; }
    }
}
