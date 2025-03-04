using MeisterSoft.Vector.Domain.Entities.Base;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain
{
    public static class EnumerableUserTaskStatusExtensions
    {
        public static UserTaskStatus GetAggregateStatus(this IEnumerable<UserTaskStatus> statuses)
        {
            if (statuses.All(status => status == UserTaskStatus.New))
                return UserTaskStatus.New;

            if (statuses.All(status => status == UserTaskStatus.InProgress))
                return UserTaskStatus.InProgress;

            if (statuses.All(status => status == UserTaskStatus.Paused))
                return UserTaskStatus.Paused;

            if (statuses.All(status => status == UserTaskStatus.InReview))
                return UserTaskStatus.InReview;

            if (statuses.All(status => status == UserTaskStatus.Decline))
                return UserTaskStatus.Decline;

            if (statuses.All(status => status == UserTaskStatus.Done))
                return UserTaskStatus.Done;

            return UserTaskStatus.InProgress;
        }
    }
}
