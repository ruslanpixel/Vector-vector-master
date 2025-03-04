using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Iterations
{
    [Obfuscation(Exclude = true)]
    public class IterationListModel
    {
        public Guid Id { get; set; }

        public IterationActiveStatus ActiveStatus { get; set; }

        public int CommentsCount { get; set; }

        public IterationDateRangeModel DateRange { get; set; }
    }
}
