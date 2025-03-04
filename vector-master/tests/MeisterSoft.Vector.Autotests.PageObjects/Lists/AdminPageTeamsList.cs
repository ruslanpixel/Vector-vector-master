using MeisterSoft.Vector.Autotests.PageObjects.Cards;
using MeisterSoft.Vector.Autotests.PageObjects.Common;
using MeisterSoft.Vector.Autotests.PageObjects.Enums;
using MeisterSoft.Vector.Autotests.PageObjects.ModalPages;
using MeisterSoft.Vector.Autotests.PageObjects.Pages;
using MeisterSoft.Vector.Autotests.PageObjects.Tabs.AdminPageTabs;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Autotests.PageObjects.Lists
{
    public class AdminPageTeamsList : NestedPageObject
    {
        private const string addGroupButtonTag = "mat-toolbar > button";
        private const string groupCardTag = ".mat-list-item";

        private readonly List<AdminPageTeamsListCard> teams = new List<AdminPageTeamsListCard>();

        public AdminPageTeamsList(IWebDriver webDriver, IWebElement selfElement,
            ItemsLoadingMode loadingMode = ItemsLoadingMode.FirstOnly) : base(webDriver, selfElement)
        {
            Wait(addGroupButtonTag);
            LoadGroupsCards(loadingMode);
        }

        public List<AdminPageTeamsListCard> Teams => teams;

        public IList<string> GetAllTeamsNames()
        {
            LoadGroupsCards(ItemsLoadingMode.Full);
            return teams.Select(team => team.Name).ToList();
        }

        public int GetTeamUsersCount(string teamName)
        {
            LoadGroupsCards(ItemsLoadingMode.Full);
            return teams
                .Where(team => team.Name == teamName)
                .FirstOrDefault()
                .GetTeamMembersCount();
        }

        public int GetTeamsCount()
        {
            LoadGroupsCards(ItemsLoadingMode.Full);
            return teams.Count();
        }

        public void LoadGroupsCards(ItemsLoadingMode loadingMode)
        {
            teams.Clear();
            if (loadingMode == ItemsLoadingMode.None)
            {
                return;
            }
            List<IWebElement> cardElements = selfElement.FindElements(By.CssSelector(groupCardTag)).ToList();
            if (cardElements.Any())
            {
                if (loadingMode == ItemsLoadingMode.FirstOnly)
                {
                    teams.Add(new AdminPageTeamsListCard(driver, cardElements.First()));
                }
                else
                {
                    foreach (IWebElement cardElement in cardElements)
                    {
                        teams.Add(new AdminPageTeamsListCard(driver, cardElement));
                    }
                }
            }
        }

        public AdminPageTeamsList CreateNewTeam(string teamName)
        {
            Click(addGroupButtonTag);
            return new EditTeamModalPage(driver)
                 .CreateOrEditTeam(teamName);
        }

        public AdminPageTeamsList EditTeam(string oldTeamName, string newTeamName)
        {
            LoadGroupsCards(ItemsLoadingMode.Full);

            AdminPageTeamsListCard teamCardToEdit = teams
                .Where(team => team.Name == oldTeamName)
                .FirstOrDefault();

            if (teamCardToEdit == null)
            {
                throw new Exception($"Team with name {oldTeamName} not found!");
            }

            return teamCardToEdit.EditTeam(newTeamName);
        }

        public TeamsAdminPageTab SelectTeamByName(string name)
        {
            LoadGroupsCards(ItemsLoadingMode.Full);
            AdminPageTeamsListCard teamCard = teams
                .Where(team => team.Name == name)
                .FirstOrDefault();

            teamCard.Click();

            return new TeamsAdminPageTab(driver, Wait("app-teams-page-container"));
        }

        public AdminPageTeamsListCard GetTeamCardByTeamName(string name)
        {
            LoadGroupsCards(ItemsLoadingMode.Full);
            AdminPageTeamsListCard teamCard = teams
                .Where(team => team.Name == name)
                .FirstOrDefault();

            return teamCard;
        }
    }
}
