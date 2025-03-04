using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public class TotalLaborAccountingPermissions
    {
        private readonly IReadOnlyCollection<string> _permissions;

        public TotalLaborAccountingPermissions(IReadOnlyCollection<string> permissions)
        {
            _permissions = permissions;
        }

        public bool HasRead()
        {
            return _permissions.Contains(Api.Permissions.TotalLaborAccounting.Read);
        }

        public bool HasReadOnlyMyTeams()
        {
            return
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.Read) == false &&
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.ReadOnlyMyProjects) == false &&
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.ReadOnlyMyTeams);
        }

        public bool HasReadOnlyMyProjects()
        {
            return
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.Read) == false &&
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.ReadOnlyMyProjects) &&
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.ReadOnlyMyTeams) == false;
        }

        public bool HasReadOnlyMyTeamsAndProjects()
        {
            return
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.Read) == false &&
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.ReadOnlyMyProjects) &&
                _permissions.Contains(Api.Permissions.TotalLaborAccounting.ReadOnlyMyTeams);
        }
    }
}
