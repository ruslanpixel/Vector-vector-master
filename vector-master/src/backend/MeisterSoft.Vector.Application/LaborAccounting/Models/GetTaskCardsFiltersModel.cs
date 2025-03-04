using MeisterSoft.Vector.Application.Models;
using System;

namespace MeisterSoft.Vector.Application.LaborAccounting.Models
{
    public class GetTaskCardsFiltersModel
    {
        public DateRangeModel Duration { get; set; }

        public Guid[] ProjectIds { get; set; }

        public Guid[] MarkIds { get; set; }

        public Guid[] AuthorIds { get; set; }
    }
}
