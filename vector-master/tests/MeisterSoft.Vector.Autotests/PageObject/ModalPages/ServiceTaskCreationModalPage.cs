using MeisterSoft.Vector.Autotests.PageObject.Common;
using MeisterSoft.Vector.Autotests.PageObject.Lists;
using MeisterSoft.Vector.Autotests.PageObject.Pages;
using MeisterSoft.Vector.Autotests.PageObject.Tabs.AdminPageTabs;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.Autotests.PageObject.ModalPages
{
    public class ServiceTaskCreationModalPage : PageObjectBase
    {
        public const string modalPageServiceTaskTag = "#mat-dialog-";
        public const string nameOfServiceTaskTag = "app-edit-service-task mat-form-field:nth-child(1) input";
        public const string codeOfServiceTaskTag = "app-edit-service-task mat-form-field:nth-child(2) input";
        public const string descriptionOfServiceTaskTag = "app-edit-service-task textarea";
        public const string serviceTaskCancellationButtonTag = "button.mat-stroked-button.mat-warn";
        public const string serviceTaskSavingButtonTag = "app-edit-service-task > div > button.mat-flat-button.mat-accent";

        private readonly ServiceTasksAdminPageTab _serviceTasksAdminPageTab;

        public ServiceTaskCreationModalPage(IWebDriver webDriver, 
            ServiceTasksAdminPageTab serviceTasksAdminPageTab) : base(webDriver)
        {
            _serviceTasksAdminPageTab = serviceTasksAdminPageTab;
        }

        public string GetNameValue()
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

        public void ClickCancellationButton()
        {
            Click(driver.FindElement(By.CssSelector(serviceTaskCancellationButtonTag)));
        }

        public void ClickSavingButton()
        {
            Click(driver.FindElement(By.CssSelector(serviceTaskSavingButtonTag)));
        }

        public ServiceTasksAdminPageTab CreateOrEditServiceTask(string name, string code, string description)
        {
            SetName(name);
            SetCode(code);
            SetDescription(description);
            ClickSavingButton();
            WaitUntilModuleDisappears(modalPageServiceTaskTag);
            WaitingInMilliseconds(1000);

            return _serviceTasksAdminPageTab;
        }

        public ServiceTasksAdminPageTab CancelEditing(string name, string code, string description)
        {
            SetName(name);
            SetCode(code);
            SetDescription(description);
            ClickCancellationButton();
            WaitUntilModuleDisappears(modalPageServiceTaskTag);
            WaitingInMilliseconds(1000);

            return _serviceTasksAdminPageTab;
        }
    }

}
