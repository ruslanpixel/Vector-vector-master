using MeisterSoft.Vector.Autotests.PageObjects.Common;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Pages
{
    public class ProjectsPage : PageObjectBase
    {

        private const string addProjectButtonTag = "app-fixed-add-button > button";
        public ProjectsPage(IWebDriver webDriver) : base(webDriver)
        {
        }

    }
}
