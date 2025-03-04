using MeisterSoft.Vector.Application.Models.IterationComments;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Iterations
{
    [Obfuscation(Exclude = true)]
    public class IterationModel
    {
        public Guid Id { get; set; }

        public CheckListModel CheckList { get; set; }

        public IterationActiveStatus ActiveStatus { get; set; }

        public CheckListRole? CurrentInspectorRole { get; set; }

        public IterationCheckModel[] Checks { get; set; }

        public IterationCommentModel[] Comments { get; set; }

        public IterationDateRangeModel DateRange { get; set; }
    }
}
