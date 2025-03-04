using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using MeisterSoft.Vector.Autotests.Tools.Browsers;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Autotests.Tools.Auth
{
    public class AuthManager
    {
        private HttpClient client = new HttpClient() { BaseAddress = new Uri(Settings.Domain) };

        private AuthClient authClient;

        private const string password = "Qwerty123";
        private const string baseLogin = "autotest.";

        private const string adminPanelPagePostfix = "admin-panel/users";
        private const string workPlanStartPagePostfix = "work-plan";
        private const string projectsStartPagePostfix = "projects";
        private const string timesheetStartPagePostfix = "timesheet";

        public AuthManager()
        {
            authClient = new AuthClient(new HttpClientFacade(client, null));
        }

        private async Task<TokensModel> GetTokenForRole(VectorRole role)
        {
            LoginModel loginModel = new LoginModel()
            {
                Username = $"{baseLogin}{role.ToString().ToLower()}",
                Password = password
            };
            return await authClient.Login(loginModel).Value();
        }

        public async Task<Browser> AuthorizeThrougApiAs(Browser browser, VectorRole role)
        {
            browser.WebDriver.Navigate().GoToUrl(Settings.Domain);
            TokensModel tokens = await GetTokenForRole(role);
            browser.SetTokens(tokens);
            browser.WebDriver.Navigate().GoToUrl(GetStartPageURLForRole(role));
            return browser;
        }

        string GetStartPageURLForRole(VectorRole role)
        {
            switch (role)
            {
                case VectorRole.Admin:
                case VectorRole.HR:
                    return $"{Settings.Domain}{adminPanelPagePostfix}";
                case VectorRole.Director:
                    return $"{Settings.Domain}{workPlanStartPagePostfix}";
                case VectorRole.Economist:
                case VectorRole.Prod:
                    return $"{Settings.Domain}{projectsStartPagePostfix}";
                case VectorRole.TeamLeader:
                case VectorRole.Employee:
                    return $"{Settings.Domain}{timesheetStartPagePostfix}";
                default:
                    throw new Exception($"No start page for role '{role}' defined!");
            }
        }
    }
}
