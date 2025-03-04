using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Lists;
using MeisterSoft.Vector.Autotests.PageObjects.ModalPages;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using OpenQA.Selenium;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Cards
{
    public class AdminPageTeamsListCard : NestedPageObject
    {
        private const string groupNameTag = ".mat-list-text h4";
        private const string groupCountTag = ".mat-list-text p";
        public AdminPageTeamsListCard(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            Wait(groupCountTag);
        }

        public string Name => selfElement.FindElement(By.CssSelector(groupNameTag)).Text;
        public int CountOfUsers => Int32.Parse(selfElement.FindElement(By.CssSelector(groupCountTag)).Text.Remove(0, 11));
      
        public int GetTeamMembersCount()
        {
            string countString = selfElement.FindElement(By.CssSelector(groupCountTag)).Text;
            for (int i = 0; i < countString.Length; i++)
            {
                if(!char.IsDigit(countString.First()))
                {
                    countString = countString.Remove(0, 1);
                }
            }

            return Convert.ToInt32(countString);
        }

        public EditTeamModalPage OpenEditTeamModalPage()
        {
            Click(selfElement.FindElement(By.CssSelector(ButtonTag)));
            return new EditTeamModalPage(driver);
        }

        public AdminPageTeamsList EditTeam(string teamName)
        {
            return OpenEditTeamModalPage().CreateOrEditTeam(teamName);
        }

        public AdminPage Click()
        {
            Click(selfElement);

            return new AdminPage(driver);
        }
    }
}
