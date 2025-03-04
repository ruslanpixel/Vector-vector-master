using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.Common
{
    public class NestedPageObject : PageObjectBase
    {
        protected IWebElement selfElement;
        public NestedPageObject(IWebDriver webDriver, IWebElement selfElement) : base(webDriver)
        {
            this.selfElement = selfElement;
        }
    }
}
