using MeisterSoft.Common.Auth.Client.Abstractions.Models.Roles;
using MeisterSoft.Common.Auth.Client.Abstractions.Models.User;
using MeisterSoft.Vector.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public class TestUser
    {
        public Guid Id { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public string DisplayName => UserName;

        public IEnumerable<string> Roles { get; set; }

        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public Guid ProviderId { get; set; }

        public AuthUserModel ToAuthUserModel()
        {
            return new AuthUserModel
            {
                Id = Id,
                UserName = UserName,
                Email = Email,
                Roles = Roles.Select(role => new RoleModel { Name = role }).ToArray(),
                ProviderId = ProviderId
            };
        }

        public UserClientModel ToUserClientModel()
        {
            return new UserClientModel
            {
                Id = Id,
                UserName = UserName,
                Email = Email,
                Roles = Roles.Select(role => new RolePermissionRelationsByRoleClientModel { Name = role }).ToArray()
            };
        }

        public ShortUserClientModel ToShortUserClientModel()
        {
            return new ShortUserClientModel
            {
                Id = Id,
                UserName = UserName,
                Email = Email
            };
        }
    }
}
