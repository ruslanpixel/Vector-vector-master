using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Application.Queries.Planning.Dtos
{
    public class TaskUserPairDto
    {
        public Guid TaskId { get; set; }

        public Guid UserId { get; set; }

        public Guid UserTaskId { get; set; }

        public UserTaskStatus UserTaskStatus { get; set; }
    }
}
