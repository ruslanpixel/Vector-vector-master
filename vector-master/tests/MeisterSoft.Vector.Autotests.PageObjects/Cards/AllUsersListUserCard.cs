using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.ModalPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MeisterSoft.Vector.Autotests.PageObjects.Cards
{
    public class AllUsersListUserCard : NestedPageObject
    {
        private const string userNameTag = ".mat-list-text h4";
        private const string userCardTag = "mat-list-option";
        private const string checkBoxTag = ".mat-pseudo-checkbox";
        private const string searchFieldTag = "mat-form-field-infix";

        public AllUsersListUserCard(IWebDriver webDriver, IWebElement selfElement) : base(webDriver, selfElement)
        {
            Wait(userCardTag);
        }
        public string Name => selfElement.FindElement(By.CssSelector(userNameTag)).Text; 

        public void ChooseUser()
        {
            Click(selfElement, checkBoxTag);
        }
    }
}
