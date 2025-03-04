using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Lists;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.ModalPages
{
    public class EditTeamModalPage : PageObjectBase
    {
        private const string selfTag = "app-create-team";
        public EditTeamModalPage(IWebDriver webDriver) : base(webDriver)
        {
            WaitInElement(Wait(selfTag), InputTag);
        }

        private void SetTeamName(string name)
        {
            SendKeys(driver.FindElement(By.CssSelector($"{selfTag} {InputTag}")), name);
        }

        private void ClickButton(int buttonIndex)
        {
            Click(driver.FindElements(By.CssSelector($"{selfTag} {ButtonTag}"))[buttonIndex]);
        }

        private void ClickApplyButton() => ClickButton(1);

        private void ClickCancelButton() => ClickButton(0);

        public AdminPageTeamsList CreateOrEditTeam(string teamName)
        {
            SetTeamName(teamName);
            ClickApplyButton();
            WaitUntilModuleDisappears(selfTag);
            WaitingInMilliseconds(1000);

            return new AdminPage(driver)
                .OpenTeamsAdminPageTab()
                .GetTeamsList();
        }

        public AdminPageTeamsList Cancel(string teamName)
        {
            ClickCancelButton();
            WaitUntilModuleDisappears(selfTag);

            return new AdminPage(driver)
                .OpenTeamsAdminPageTab()
                .GetTeamsList();
        }

    }
}
