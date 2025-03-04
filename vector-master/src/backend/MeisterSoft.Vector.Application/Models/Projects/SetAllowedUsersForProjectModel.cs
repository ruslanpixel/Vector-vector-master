using System;

namespace MeisterSoft.Vector.Application.Models.Projects
{
    public class SetAllowedUsersForProjectModel
    {
        public Guid ProjectId { get; set; }

        public Guid[] AllowedUserIds { get; set; }
    }
}
