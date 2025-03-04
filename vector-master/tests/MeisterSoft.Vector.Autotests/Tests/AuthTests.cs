using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.Tests.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MeisterSoft.Vector.Autotests.PageObjects.Panels;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Autotests.Tools.Attributes;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using MeisterSoft.Vector.Autotests.Tools;

namespace MeisterSoft.Vector.Autotests.Tests
{
    [TestClass]
    public class AuthTests : TestsBase
    {
        private const int LoginPageLoadingWait = 200;

        [ObservableTestMethod]
        public void LoginAsAdmin()
        {
            LoginPage loginPage = GetLoginPage();
            loginPage.InputLogin("autotest.admin");
            loginPage.InputPassword("Qwerty123");
            PageObjectBase page = loginPage.LoginAsRole(VectorRoleForUITests.Admin);
            string URL = driver.Url;
            Assert.AreEqual(URL, "http://vector-autotest.meistersoft.ru/admin-panel/users");
            new NavigationPanel(driver).LogOut();
        }

        [ObservableTestMethod]
        public void LoginWithoutRole()
        {
            LoginPage loginPage = GetLoginPage();
            loginPage.InputLogin("autotest.norole");
            loginPage.InputPassword("Qwerty123");
            loginPage.LoginAsRole(VectorRoleForUITests.NoRole);
            Assert.AreEqual("У пользователя нет прав доступа", loginPage.GetAuthErrorMessage());
        }

        [ObservableTestMethod]
        public void Logout()
        {
            AuthorizeThrougApiAs(VectorRole.Admin);
            LoginPage logoutResult = navigationPanel.LogOut();
            Assert.IsTrue(logoutResult.IsLoginPage());
        }

        [ObservableTestMethod]
        public void UnregisteredUserLogin()
        {
            //Arrange
            LoginModel invalidUser = new LoginModel() { Username = "abra", Password = "kadabra" };
            LoginPage loginPage = GetLoginPage();
            //Act
            bool loginisSuccessfull = new LoginPage(driver).LoginIsSuccessfull(invalidUser);
            //Assert
            Assert.IsFalse(loginisSuccessfull);
            Assert.AreEqual("Неправильный логин/пароль", loginPage.GetAuthErrorMessage());
        }

        [ObservableTestMethod]
        public void WrongPassword()
        {
            //Arrange
            LoginModel invalidUser = new LoginModel() { Username = "autotest.admin", Password = "qwerty123" };
            LoginPage loginPage = GetLoginPage();
            //Act
            bool loginisSuccessfull = new LoginPage(driver).LoginIsSuccessfull(invalidUser);
            //Assert
            Assert.IsFalse(loginisSuccessfull);
            Assert.AreEqual("Неправильный логин/пароль", loginPage.GetAuthErrorMessage());
        }

        [ObservableTestMethod]
        public void UsernameAndAvatarDisplayed()
        {
            //Arrange
            LoginPage loginPage = GetLoginPage();
            AuthorizeThrougApiAs(VectorRole.Prod);
            //Act
            navigationPanel = new NavigationPanel(driver);
            //Assert
            Assert.IsTrue(navigationPanel.UserNameIsDisplayed());
            Assert.IsTrue(navigationPanel.UserAvatarIsDisplayed());
        }

        private LoginPage GetLoginPage()
        {
            browser.WebDriver.Navigate().GoToUrl(Settings.Domain);
            WaitInMilliseconds(LoginPageLoadingWait);
            if (driver.Url.Contains("login"))
            {
                return new LoginPage(driver);
            }
            else
            {
                return new NavigationPanel(driver).LogOut();
            }
        }

    }
}
