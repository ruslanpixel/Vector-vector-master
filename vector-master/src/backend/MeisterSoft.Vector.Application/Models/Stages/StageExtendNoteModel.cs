using System;
using System.Collections.Generic;
using System.Reflection;
using MeisterSoft.Vector.Application.Models.StageMasks;

namespace MeisterSoft.Vector.Application.Models.Stages
{
    //todo: ренейм ту StageNoteModel
    [Obfuscation(Exclude = true)]
    public class StageExtendNoteModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateRangeModel DateRange { get; set; }

        public int TasksCount { get; set; }

        public ICollection<StageExtendNoteModel> Children { get; set; } = new List<StageExtendNoteModel>();

        public ICollection<StageMarkNodeModel> StageMarks { get; set; }

        public int StageMarksCount { get; set; }

        public bool IsSpecial { get; set; }

        public int IncomesCount { get; set; }

        public int ExpensesCount { get; set; }

        public int DocumentsCount { get; set; }

        public decimal Cost { get; set; }
    }
}
