using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Diagnostics;
using OpenQA.Selenium.Support.UI;
using System.Linq;
using MeisterSoft.Vector.Autotests.Tools.Logging;
using MeisterSoft.Vector.Autotests.Tools.Exceptions;
using MeisterSoft.Vector.Autotests.Tools;

namespace MeisterSoft.Vector.Autotests.PageObjects.Common
{
    public abstract class PageObjectBase
    {
        protected readonly IWebDriver driver;
        public WebDriverWait Waiter { get; set; }

        protected const string InputTag = "input";
        protected const string SpanTag = "span";
        protected const string DivTag = "div";
        protected const string ButtonTag = "button";
        private const string loginPageLogogTag = "mat-card > div.logo-wrapper > img";

        public PageObjectBase(IWebDriver webDriver)
        {
            driver = webDriver;
            Waiter = new WebDriverWait(driver, TimeSpan.FromSeconds(Settings.WaitTimeInSecond));
        }

        public bool IsLoginPage()
        {
            return driver.FindElements(By.CssSelector(loginPageLogogTag)).Any();
        }

        protected void UpdateWait(int second = 1)
        {
            try
            {
                this.Waiter = new WebDriverWait(driver, TimeSpan.FromSeconds(second));
            }
            catch (Exception ex)
            {
                throw new TestException(driver, ex);
            }
        }

        protected void WaitingForMultipleItems(By by, int shouldBe)
        {
            try
            {
                Waiter.Until(drv => drv.FindElements(by).Count == shouldBe);
            }
            catch (Exception ex)
            {
                throw new TestException(driver, ex);
            }
        }

        protected void WaitingInMilliseconds(int milliseconds) => System.Threading.Thread.Sleep(milliseconds);

        protected void Waiting(TimeSpan time) => System.Threading.Thread.Sleep(time);

        protected IWebElement Wait(string tag)
        {
            try
            {
                return Waiter.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(By.CssSelector(tag)));
            }
            catch (Exception ex)
            {
                StackTrace trace = new StackTrace();
                var frames = trace.GetFrames();
                throw new TestException(driver, ex);
            }
        }

        protected System.Collections.ObjectModel.ReadOnlyCollection<IWebElement> WaitWebElements(string tag)
        {
            try
            {
                Wait(tag);
                return driver.FindElements(By.CssSelector(tag));
            }
            catch (Exception ex)
            {
                throw new TestException(driver, ex);
            }
        }

        protected IWebElement WaitInElement(IWebElement parentElement, string tag)
        {
            try
            {
                Wait(tag);
                return parentElement.FindElement(By.CssSelector(tag));
            }
            catch (Exception ex)
            {
                throw new TestException(driver, ex);
            }
        }

        protected IWebElement WaitInElement(string parentElementTag, string tag)
        {
            return WaitInElement(Wait(parentElementTag), tag);
        }

        protected IWebElement Wait(IWebElement element)
        {
            try
            {
                return Waiter.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(element));
            }
            catch (Exception ex)
            {
                throw new TestException(driver, ex);
            }

        }

        protected bool WaitUntilModuleDisappears(string tag, double timeInSecond = 2)
        {
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(timeInSecond))
                    .Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(By.CssSelector(tag)));

                return true;
            }
            catch (WebDriverTimeoutException) { return false; }
        }

        protected void Click(IWebElement elementForClick, string expectedElementTag = null)
        {
            TryClick(elementForClick, expectedElementTag);
        }

        protected void Click(IWebElement parentElement, string tagOFElementForClick, string expectedElementTag = null)
        {
            TryClick(parentElement.FindElement(By.CssSelector(tagOFElementForClick)), expectedElementTag);
        }

        protected void Click(string tagOfElementForClick, string expectedElementTag = null)
        {
            TryClick(Wait(tagOfElementForClick), expectedElementTag);
        }

        protected void MoveСursorToElement(string elementForClickTag)
        {
            var elementForClick = Wait(elementForClickTag);
            Actions actions = new Actions(driver);
            actions.MoveToElement(elementForClick).Build().Perform();
            Wait(elementForClick);
        }

        protected void MoveСursorToElement(IWebElement elementForClick)
        {
            Actions actions = new Actions(driver);
            actions.MoveToElement(elementForClick).Build().Perform();
            Wait(elementForClick);
        }

        private bool TryClick(IWebElement elementForClick, string expectedElementTag = null)
        {
            int countOfError = 0;
            while (countOfError < 3)
            {
                try
                {
                    MoveСursorToElement(elementForClick);
                    elementForClick.Click();

                    if (expectedElementTag != null)
                        Wait(expectedElementTag);

                    return true;
                }
                catch (Exception ex)
                {
                    LogManager.Instance.Log("_____" + ex);
                    countOfError++;
                    UpdateWait();
                    if (countOfError >= 3)
                    {
                        throw new TestException(driver,
                            new Exception("Невозможно нажать на элемент или ожидаемый элемент не найден. \n\r" + ex.Message));
                    }
                    WaitingInMilliseconds(500);
                }
                finally { UpdateWait(Settings.WaitTimeInSecond); };
            }
            return false;
        }

        protected void SendKeys(IWebElement element, string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                Send(element, message);
            }
        }

        protected void SendKeys(string elementTag, string message)
        {
            IWebElement element = Wait(elementTag);
            Send(element, message);

            Waiter.Until(drv => driver.FindElement(By.CssSelector(elementTag)).GetAttribute("value") == message);
        }

        private void Send(IWebElement element, string message)
        {
            try
            {
                Click(element);
                element.Clear();
                element.SendKeys(message);
            }
            catch (Exception ex)
            {
                throw new TestException(driver, ex);
            }

        }

        protected void SendKeysByUser(string elementTag, string message)
        {
            SendKeysByUser(Wait(elementTag), message);
        }

        protected void SendKeysByUser(IWebElement element, string message)
        {
            Wait(element);

            Click(element);
            element.Clear();
            char[] mass = message.ToCharArray();
            foreach (char item in mass)
            {
                element.SendKeys(item.ToString());
                WaitingInMilliseconds(25);
            }
        }

        protected void ClearByUser(IWebElement element)
        {
            for (int i = 0; i < 3; i++)
                element.SendKeys(Keys.Control + 'A' + Keys.Backspace);
        }

        protected string GetTextFromInput(IWebElement webElement) => Wait(webElement).GetAttribute("value");

        protected string GetTextFromInput(string tag) => Wait(tag).GetAttribute("value");

        protected void WaitClassInWebElement(string elementSelector, string className)
        {
            Waiter.Until(drv => driver
                .FindElement(By.CssSelector(elementSelector))
                .GetAttribute("class")
                .Contains(className));
        }

        protected void DragAndDrop(IWebElement from, IWebElement to)
        {
            try
            {
                Actions builder = new Actions(driver);
                builder.ClickAndHold(from)
                    .MoveToElement(to)
                    .Release(to)
                    .Build()
                    .Perform();
            }
            catch (Exception ex)
            {
                throw new TestException(driver, ex);
            }
        }
        protected void DragAndDrop(string from, string to)
        {
            IWebElement fromElement = Wait(from);
            IWebElement toElement = Wait(to);

            DragAndDrop(fromElement, toElement);
        }

        public bool IsAlertOnThePage()
        {
            throw new NotImplementedException();
        }
        public void GoToUrl(string url)
        {
            driver.Navigate().GoToUrl(url);
        }
    }
}
