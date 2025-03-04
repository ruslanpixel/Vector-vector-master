using MeisterSoft.Vector.Application.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Html5;
using System;

namespace MeisterSoft.Vector.Autotests.Tools.Browsers
{
    public class Browser : IDisposable
    {
        public Browser(IWebDriver webDriver)
        {
            WebDriver = webDriver;
        }

        public int Index {get; set;}
        public IWebDriver WebDriver { get; set; }
        public bool IsFree { get; set; } = true;


        public void SetTokens(TokensModel tokens)
        {
            bool hasWebStorage = (WebDriver as IHasWebStorage).HasWebStorage;
            if (hasWebStorage)
            {
                (WebDriver as IHasWebStorage).WebStorage.SessionStorage.SetItem("access_token", tokens.AccessToken);
                (WebDriver as IHasWebStorage).WebStorage.SessionStorage.SetItem("refresh_token", tokens.RefreshToken);
            }
            else
            {
                IJavaScriptExecutor jsExec = (IJavaScriptExecutor)WebDriver;
                jsExec.ExecuteScript($"localStorage.setItem('access_token', '{tokens.AccessToken}');");
                jsExec.ExecuteScript($"localStorage.setItem('refresh_token', '{tokens.RefreshToken}');");
            }
        }

        public void ResetTokens()
        {
            SetTokens(new TokensModel() { AccessToken = "", RefreshToken = "" });
        }
        public void Dispose()
        {
            WebDriver.Close();
        }
    }
}
