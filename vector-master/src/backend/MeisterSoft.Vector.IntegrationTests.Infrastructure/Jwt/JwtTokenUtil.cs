using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Jwt
{
    public static class JwtTokenUtil
    {
        public static string CreateAccessToken(TestUser user)
        {
            BearerTokensOptions _bearerTokenOptions = new BearerTokensOptions();

            var claims = new List<Claim>
            {
                // Unique Id for all Jwt tokes
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString(), ClaimValueTypes.String,
                    _bearerTokenOptions.Issuer),
                // Issuer
                new Claim(JwtRegisteredClaimNames.Iss, _bearerTokenOptions.Issuer, ClaimValueTypes.String,
                    _bearerTokenOptions.Issuer),
                // Issued at
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                    ClaimValueTypes.Integer64, _bearerTokenOptions.Issuer),
                //UserId
                new Claim(JwtRegisteredClaimNames.Sid, user.Id.ToString(), ClaimValueTypes.Sid,
                    _bearerTokenOptions.Issuer),
                //UserName
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName, ClaimValueTypes.String,
                    _bearerTokenOptions.Issuer),
                new Claim(CustomClaimNames.UserName, user.UserName, ClaimValueTypes.String,
                    _bearerTokenOptions.Issuer),
                new Claim(CustomClaimNames.DisplayName, user.DisplayName ?? user.UserName, ClaimValueTypes.String,
                    _bearerTokenOptions.Issuer)
            };

            // add roles
            var roles = VectorRole.AllRoles();

            foreach (var role in roles)
            {
                claims.Add(new Claim(CustomClaimNames.Role, role, ClaimValueTypes.String,
                    _bearerTokenOptions.Issuer));
            }
            var credentials = new SigningCredentials(TestJwtSecretKeyContainer.Key, SecurityAlgorithms.HmacSha256);
            var dateTime = DateTime.UtcNow;


            var token = new JwtSecurityToken(
                issuer: _bearerTokenOptions.Issuer,
                audience: _bearerTokenOptions.Audience,
                claims: claims,
                notBefore: dateTime,
                expires: dateTime.AddMinutes(_bearerTokenOptions.AccessTokenExpirationMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }       
    }
}
