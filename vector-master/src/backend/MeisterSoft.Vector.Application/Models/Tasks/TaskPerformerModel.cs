using System;

namespace MeisterSoft.Vector.Application.Models.Tasks
{
    public class TaskPerformerModel
    {
        public Guid UserId { get; set; }

        public Guid TeamId { get; set; }

        public Guid UserTaskId { get; set; }

        public TaskPerformerModel()
        {

        }

        public TaskPerformerModel(Guid userId, Guid teamId)
        {
            UserId = userId;
            TeamId = teamId;
        }
    }
}
