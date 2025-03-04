using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    [Obsolete("Добавить миграцию DirectExpense_Removed")]
    public class DirectExpense : Entity
    {
        public string Type { get; set; }

        [Column(TypeName = "Money")]
        public decimal Amount { get; set; }

        public string Description { get; set; }

        public Guid ProjectId { get; set; }
        public Project Project { get; set; }
    }
}
