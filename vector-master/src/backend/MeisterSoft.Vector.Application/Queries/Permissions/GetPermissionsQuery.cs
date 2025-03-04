using MeisterSoft.Common.Auth.Client.Abstractions.Clients.Permissions;
using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Permissions
{
    public sealed class GetPermissionsQuery
    {
        private readonly IPermissionsClient _permissionsClient;

        public GetPermissionsQuery(IPermissionsClient permissionsClient)
        {
            _permissionsClient = permissionsClient;
        }

        public async Task<PermissionModel[]> ExecuteAsync()
        {
            var permissions = await _permissionsClient.GetPermissions();

            return permissions
                .Select(permission => new PermissionModel
                {
                    Id = permission.Id,
                    Name = permission.Name,
                    Type = permission.Type
                })
                .ToArray();
        }
    }
}
