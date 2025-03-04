using Microsoft.IdentityModel.Tokens;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Jwt
{
    public static class TestJwtSecretKeyContainer
    {
        private static readonly byte[] keyBytes = new byte[100];

        public static SymmetricSecurityKey Key => new SymmetricSecurityKey(keyBytes);
    }
}
