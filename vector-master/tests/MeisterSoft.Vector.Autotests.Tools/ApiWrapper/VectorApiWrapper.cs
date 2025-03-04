using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using System;
using System.Net.Http;

namespace MeisterSoft.Vector.Autotests.Tools.ApiWrapper
{
    public class VectorApiWrapper
    {
        private static VectorApiWrapper instance;

        private HttpClient client;

        private readonly VectorApi api;

        public VectorApiWrapper()
        {
            api = GetApi();
        }

        public VectorApi Api => api;

        public static VectorApiWrapper Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new VectorApiWrapper();
                }
                return instance;
            }
        }

        public VectorApi GetApi()
        {
            client = new HttpClient() { BaseAddress = new Uri(Settings.Domain) };
            VectorApi newApi = new VectorApi(client, null);
            TokensModel tokens = newApi.Auth.Login(GetGodLoginModel()).GetAwaiter().GetResult().Value;

            if (client.DefaultRequestHeaders.Contains("Authorization"))
            {
                client.DefaultRequestHeaders.Remove("Authorization");
            }

            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {tokens.AccessToken}");
            return newApi;
        }

        private LoginModel GetGodLoginModel() => new LoginModel() { Username = Settings.godLogin, Password = Settings.godPassword };
    }
}
