using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Models.Counterparies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class ExpenseGetModel
    {
        public Guid Id { get; set; }

        public IEnumerable<DocumentInfoModel> Documents { get; set; } = new HashSet<DocumentInfoModel>();

        public string Name { get; set; }

        public decimal Amount { get; set; }

        public CounterpartyModel Counterparty { get; set; }

        public ExpenseGetModel()
        {

        }

        public ExpenseGetModel(StageExpense stageExpense)
        {
            Id = stageExpense.Id;
            Name = stageExpense.Name;
            Amount = stageExpense.Amount;
            Documents = stageExpense?.DocumentRelations?
                .Select(dr => dr.Document)
                .Select(d => new DocumentInfoModel { Id = d.Id, Name = d.Name, Size = d.Size })
                .ToArray();

            if (stageExpense.Counterparty != null)
                Counterparty = new CounterpartyModel(stageExpense.Counterparty);
        }
    }
}
