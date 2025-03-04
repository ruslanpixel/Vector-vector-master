using MeisterSoft.Vector.Autotests.PageObjects.Common;
using OpenQA.Selenium;
using System;
using System.Linq;
using System.Collections.Generic;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using MeisterSoft.Vector.Autotests.Tools;

namespace MeisterSoft.Vector.Autotests.PageObjects.Pages
{
    public class LoginPage : PageObjectBase
    {
        private const string loginFieldTag = "input[formControlName=username]";
        private const string passwordFieldTag = "input[formControlName=password]";
        private const string loginButtonTag = ".mat-button-wrapper";
        private const string errorMessageTag = ".error-message";

        public LoginPage(IWebDriver webDriver) : base(webDriver)
        {
        }

        public bool LoginIsSuccessfull(LoginModel userCredentials)
        {
            return InputLogin(userCredentials.Username).InputPassword(userCredentials.Password).TryLoging();
        }

        public string GetAuthErrorMessage()
        {
            WaitingInMilliseconds(500);
            return Wait(errorMessageTag).GetAttribute("textContent");
        }

        public LoginPage InputLogin(string login)
        {
            SendKeys(loginFieldTag, login);
            return new LoginPage(driver);
        }

        public LoginPage InputPassword(string password)
        {
            SendKeys(passwordFieldTag, password);
            return new LoginPage(driver);
        }

        private bool TryLoging()
        {
            Click(loginButtonTag);
            WaitingInMilliseconds(1000);
            return !driver.FindElements(By.CssSelector(errorMessageTag)).Any();
        }

        public PageObjectBase LoginAsRole(VectorRoleForUITests roleToLogin)
        {
            driver.FindElement(By.CssSelector(loginButtonTag)).Click();

            switch (roleToLogin)
            {
                case VectorRoleForUITests.Admin:
                    return new AdminPage(driver);
                case VectorRoleForUITests.NoRole:
                    return new LoginPage(driver);
                case VectorRoleForUITests.Prod:
                    return new ProjectsPage(driver);
                case VectorRoleForUITests.Economist:
                    return new ProjectsPage(driver);
                case VectorRoleForUITests.Director:
                    return new WorkPlanPage(driver);
                case VectorRoleForUITests.Employee:
                    return new TimeSheetPage(driver);
                case VectorRoleForUITests.TeamLeader:
                    return new PlanningPage(driver);
                default:
                    throw new Exception($"Mode for '{roleToLogin}' not found!");
            }
        }

        public List<VectorRoleForUITests> GetUserStartPage(LoginModel userCredentials)
        {
            if (LoginIsSuccessfull(userCredentials))
            {
                List<VectorRoleForUITests> possibleRoles = new List<VectorRoleForUITests>();
                string appendix = driver.Url.Replace(Settings.Domain, string.Empty);

                switch (appendix)
                {
                    case ("projects"):
                        possibleRoles.Add(VectorRoleForUITests.Economist);
                        possibleRoles.Add(VectorRoleForUITests.Prod);
                        break;
                    case ("timesheet"):
                        possibleRoles.Add(VectorRoleForUITests.Employee);
                        possibleRoles.Add(VectorRoleForUITests.TeamLeader);
                        break;
                    case ("admin-panel/users"):
                        possibleRoles.Add(VectorRoleForUITests.Admin);
                        possibleRoles.Add(VectorRoleForUITests.HR);
                        break;
                    case ("work-plan"):
                        possibleRoles.Add(VectorRoleForUITests.Director);
                        break;
                    case ("login"):
                        possibleRoles.Add(VectorRoleForUITests.NoRole);
                        break;
                    default:
                        throw new Exception($"Invalid Credeintials for '{userCredentials}'");
                }

                return possibleRoles;
            }
            else
            {
                throw new Exception($"Invalid Credeintials for '{userCredentials}'");
            }
        }
    }
}
