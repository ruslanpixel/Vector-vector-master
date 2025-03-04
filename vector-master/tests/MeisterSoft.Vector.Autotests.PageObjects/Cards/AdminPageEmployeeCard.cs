using MeisterSoft.Vector.Autotests.PageObjects.Common;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Cards
{
    public class AdminPageEmployeeCard : NestedPageObject
    {
        private const string teamUserCardTag = "mat-list-item";
        private const string teamUserNameTag = ".mat-list-text > h4";
        private const string teamUserRoleTag = ".mat-list-text > p:nth-child(2)";
        public AdminPageEmployeeCard(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            Wait(teamUserCardTag);
        }
        public string Name => selfElement.FindElement(By.CssSelector(teamUserNameTag)).Text;
        public string Role => selfElement.FindElement(By.CssSelector(teamUserRoleTag)).Text;
    }
}
