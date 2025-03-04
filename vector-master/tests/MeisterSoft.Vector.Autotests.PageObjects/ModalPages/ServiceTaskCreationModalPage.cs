using MeisterSoft.Vector.Autotests.PageObject.Tabs.AdminPageTabs;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObject.ModalPages
{
    public class ServiceTaskCreationModalPage : PageObjectBase
    {
        public const string modalPageServiceTaskTag = "#mat-dialog-";
        public const string nameOfServiceTaskTag = "app-edit-service-task mat-form-field:nth-child(1) input";
        public const string codeOfServiceTaskTag = "app-edit-service-task mat-form-field:nth-child(2) input";
        public const string descriptionOfServiceTaskTag = "app-edit-service-task textarea";
        public const string serviceTaskCancelButtonTag = "button.mat-stroked-button.mat-warn";
        public const string serviceTaskSaveButtonTag = "app-edit-service-task > div > button.mat-flat-button.mat-accent";

        private readonly ServiceTasksAdminPageTab _serviceTasksAdminPageTab;

        public ServiceTaskCreationModalPage(IWebDriver webDriver, 
            ServiceTasksAdminPageTab serviceTasksAdminPageTab) : base(webDriver)
        {
            _serviceTasksAdminPageTab = serviceTasksAdminPageTab;
        }

        public string GetName()
        {
            return driver.FindElement(By.CssSelector(nameOfServiceTaskTag)).GetProperty("value");
        }
        
        public void SetName(string name)
        {
            SendKeys(nameOfServiceTaskTag, name);
            SendKeys(driver.FindElement(By.CssSelector(nameOfServiceTaskTag)), name);
        }

        public void SetCode(string code)
        {
            SendKeys(driver.FindElement(By.CssSelector(codeOfServiceTaskTag)), code);
        }

        public void SetDescription(string description)
        {
            SendKeys(driver.FindElement(By.CssSelector(descriptionOfServiceTaskTag)), description);
        }

        public void ClickCancelButton()
        {
            Click(driver.FindElement(By.CssSelector(serviceTaskCancelButtonTag)));
        }

        public void ClickSaveButton()
        {
            Click(driver.FindElement(By.CssSelector(serviceTaskSaveButtonTag)));
        }

        public ServiceTasksAdminPageTab CreateOrEditServiceTask(string name, string code, string description)
        {
            SetName(name);
            SetCode(code);
            SetDescription(description);
            ClickSaveButton();
            WaitUntilModuleDisappears(modalPageServiceTaskTag);
 

            return _serviceTasksAdminPageTab;
        }

        public ServiceTasksAdminPageTab CancelEditing(string name, string code, string description)
        {
            SetName(name);
            SetCode(code);
            SetDescription(description);
            ClickCancelButton();
            WaitUntilModuleDisappears(modalPageServiceTaskTag);
            WaitingInMilliseconds(1000);

            return _serviceTasksAdminPageTab;
        }
    }

}
