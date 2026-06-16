using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain;
using Microsoft.IdentityModel.Tokens;

namespace MeisterSoft.Vector.Application
{
    /// <summary>
    /// STUB FALLBACK (local bring-up only). The original Auth service image is lost and
    /// its decompiled source is not rebuildable, so identity/roles/permissions cannot be
    /// resolved normally. When VECTOR_STANDALONE_STUB=1 the API treats every caller as a
    /// super-admin with all roles and permissions, and self-issues JWTs. NOT FOR
    /// PRODUCTION — restore a real Auth service to get genuine authentication/authorization.
    /// </summary>
    public static class StandaloneStubAuth
    {
        public static bool Enabled =>
            Environment.GetEnvironmentVariable("VECTOR_STANDALONE_STUB") == "1";

        public static readonly Guid AdminId = new Guid("11111111-1111-1111-1111-111111111111");

        public static PermissionModel[] AllPermissions()
        {
            var result = new List<PermissionModel>();
            foreach (var name in MeisterSoft.Vector.Api.Permissions.GetPermissionNames())
                foreach (var type in MeisterSoft.Vector.Api.Permissions.GetPermissionTypes(name))
                    result.Add(new PermissionModel
                    {
                        Id = Guid.NewGuid(),
                        Name = name,
                        Type = type
                    });
            return result.ToArray();
        }

        public static string[] AllPermissionStrings()
        {
            return AllPermissions().Select(p => $"{p.Name}.{p.Type}").ToArray();
        }

        public static RoleModel[] AdminRoles()
        {
            var permissions = AllPermissions();
            return VectorRole.AllRoles()
                .Select(roleName => new RoleModel
                {
                    Id = DeterministicGuid(roleName),
                    Name = roleName,
                    Permissions = permissions
                })
                .ToArray();
        }

        public static CurrentUserInfo BuildCurrentUserInfo(string token)
        {
            return new CurrentUserInfo
            {
                Id = AdminId,
                UserName = "admin",
                DisplayName = "Standalone Administrator",
                FirstName = "Standalone",
                LastName = "Administrator",
                Email = "admin@localhost",
                UserType = "Local",
                Roles = AdminRoles(),
                Token = token,
                Permissions = AllPermissionStrings()
            };
        }

        public static CurrentUserModel BuildCurrentUserModel()
        {
            return new CurrentUserModel
            {
                Id = AdminId,
                UserName = "admin",
                DisplayName = "Standalone Administrator",
                Email = "admin@localhost",
                Roles = AdminRoles()
            };
        }

        public static TokensModel MintAdminTokens(TokenValidationParameters tokenValidationParameters)
        {
            var key = (SymmetricSecurityKey)tokenValidationParameters.IssuerSigningKey;
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim("username", "admin"),
                new Claim("userId", AdminId.ToString()),
                new Claim("sub", AdminId.ToString())
            };
            foreach (var roleName in VectorRole.AllRoles())
                claims.Add(new Claim("user_role", roleName));

            var jwt = new JwtSecurityToken(
                issuer: tokenValidationParameters.ValidIssuer,
                audience: tokenValidationParameters.ValidAudience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: credentials);

            return new TokensModel
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(jwt),
                RefreshToken = Guid.NewGuid().ToString()
            };
        }

        private static Guid DeterministicGuid(string text)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
                return new Guid(md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(text)));
        }
    }
}
