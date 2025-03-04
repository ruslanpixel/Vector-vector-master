using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class TotalBalanceModel
    {
        public decimal TotalIncomes { get; set; }

        public decimal TotalExpenses { get; set; }
    }
}
