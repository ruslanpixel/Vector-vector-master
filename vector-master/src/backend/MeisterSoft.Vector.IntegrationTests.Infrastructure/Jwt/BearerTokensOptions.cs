namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Jwt
{
    public class BearerTokensOptions
    {
        public string Key { set; get; }
        public string Issuer { set; get; } = "http://webapi";
        public string Audience { set; get; } = "http://frontend";
        public int AccessTokenExpirationMinutes { set; get; } = 1440;
        public int RefreshTokenExpirationMinutes { set; get; } = 2880;
        public bool AllowMultipleLoginsFromTheSameUser { set; get; } = true;
        public bool AllowSignoutAllUserActiveClients { set; get; } = false;
    }
}
