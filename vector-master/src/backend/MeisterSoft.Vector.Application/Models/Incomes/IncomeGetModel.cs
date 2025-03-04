using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class IncomeGetModel
    {
        public Guid Id { get; set; }

        public string Number { get; set; }

        public DateTime Date { get; set; }

        public decimal Prepayment { get; set; }

        //todo: возможно убрать
        public IEnumerable<DocumentInfoModel> Documents { get; set; } = new HashSet<DocumentInfoModel>();

        public string Name { get; set; }

        public decimal Amount { get; set; }

        public IncomeGetModel()
        {

        }

        public IncomeGetModel(StageIncome stageIncome)
        {
            Id = stageIncome.Id;
            Name = stageIncome.Name;
            Amount = stageIncome.Amount;
            Date = stageIncome.Date;
            Prepayment = stageIncome.Prepayment;
            Number = stageIncome.Number;
            Documents = stageIncome.DocumentRelations?
                .Select(dr => dr.Document)
                .Select(d => new DocumentInfoModel { Id = d.Id, Name = d.Name, Size = d.Size })
                .ToArray() ?? new DocumentInfoModel[0];
        }
    }
}
