using MeisterSoft.Vector.Autotests.PageObjects.Cards;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.ModalPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MeisterSoft.Vector.Autotests.PageObjects.Lists
{
    public class SelectUsersModalPageUsersList : NestedPageObject
    {
        private const string buttonTag = "button";
        private const string userCardTag = "mat-list-option";
        private List<AllUsersListUserCard> users = new List<AllUsersListUserCard>();
        public List<AllUsersListUserCard> Users => users;

        public SelectUsersModalPageUsersList(IWebDriver webDriver, IWebElement selfElement,
            ItemsLoadingMode loadingMode = ItemsLoadingMode.FirstOnly) : base(webDriver, selfElement)
        {
            Wait(buttonTag);
            LoadUsersCardList(loadingMode);
        }

        public void LoadUsersCardList(ItemsLoadingMode loadingMode)
        {
            users.Clear();
            if (loadingMode == ItemsLoadingMode.None)
            {
                return;
            }
            List<IWebElement> cardElements = selfElement.FindElements(By.CssSelector(userCardTag)).ToList();
            if (loadingMode == ItemsLoadingMode.FirstOnly)
            {
                users.Add(new AllUsersListUserCard(driver, cardElements.First()));
            }
            else
            {
                foreach (IWebElement cardElement in cardElements)
                {
                    users.Add(new AllUsersListUserCard(driver, cardElement));
                }
            }
        }

        public SelectUserModalPage ChooseUsers(int number)
        {
            LoadUsersCardList(ItemsLoadingMode.Full);
            for (int i = 0; i < number; i++)
            {
                users[i].ChooseUser();
            }

            return new SelectUserModalPage(driver);
        }
    }
}
