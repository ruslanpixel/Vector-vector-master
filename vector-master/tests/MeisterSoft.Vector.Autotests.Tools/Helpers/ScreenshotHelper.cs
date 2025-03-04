using OpenQA.Selenium;
using System;

namespace MeisterSoft.Vector.Autotests.Tools.Helpers
{
    public static class ScreenshotHelper
    {
        public static Screenshot GetScreenshot(IWebDriver driver)
        {
            ITakesScreenshot screenShotTaker = driver as ITakesScreenshot;
            if (screenShotTaker == null)
            {
                throw new Exception($"WebDriver '{driver}' does not implement ITakesScreenshot interface!");
            }
            return screenShotTaker.GetScreenshot();
        }
    }
}
