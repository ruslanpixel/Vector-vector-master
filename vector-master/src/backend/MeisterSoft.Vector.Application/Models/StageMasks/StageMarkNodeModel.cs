using MeisterSoft.Vector.Domain.StageMarks;
using System;

namespace MeisterSoft.Vector.Application.Models.StageMasks
{
    public class StageMarkNodeModel
    {
        public Guid Id { get; set; }

        public Guid MarkId { get; set; }

        public int TasksCount { get; set; }

        public StageMarkNodeModel()
        {

        }

        public StageMarkNodeModel(StageMark stageMark, int tasksCount)
        {
            Id = stageMark.Id;
            MarkId = stageMark.MarkId;
            TasksCount = tasksCount;
        }
    }
}
