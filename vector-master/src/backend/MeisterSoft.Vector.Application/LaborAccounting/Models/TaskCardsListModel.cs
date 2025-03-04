using MeisterSoft.Vector.Domain.Entities.Base;
using System.Collections.Generic;

namespace MeisterSoft.Vector.Application.LaborAccounting.Models
{
    public class TaskCardsListModel
    {
        public Dictionary<UserTaskStatus, TaskCardModel[]> Tasks { get; set; }

        public ValidFilterValuesModel ValidFilterValues { get; set; }
    }
}
