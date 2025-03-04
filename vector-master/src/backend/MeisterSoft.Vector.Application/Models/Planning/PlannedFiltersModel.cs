using MeisterSoft.Vector.Domain.Entities.Base;
using System;

namespace MeisterSoft.Vector.Application.Models.Planning
{
    public class PlannedFiltersModel
    {
        public DateRangeModel Duration { get; set; }

        public Guid[] ProjectIds { get; set; }

        public Guid[] StageIds { get; set; }

        public Guid[] MarkIds { get; set; }

        public Guid[] UserIds { get; set; }

        public UserTaskStatus[] TaskStatuses { get; set; }

        public bool OnlyWithDatesInNewStatusCount { get; set; }
    }
}
