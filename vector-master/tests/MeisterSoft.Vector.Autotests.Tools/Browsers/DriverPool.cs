using MeisterSoft.Vector.Application.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace MeisterSoft.Vector.Autotests.Tools.Browsers
{
    public class DriverPool
    {
        private static DriverPool instance;

        public static DriverPool Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DriverPool();
                }
                return instance;
            }
        }

        private DriverFactory driverFactory = new DriverFactory();

        private Browser[] browsers;
        private readonly object getBrowserLocker = new object();
        private readonly object getFreeDriverLocker = new object();
        private readonly object freeDriverLocker = new object();

        public void Initialize(int browsersCount)
        {
            browsers = new Browser[browsersCount];
            string defaulBrowserPath = GetBaseDriverPath();
            for (int i = 0; i < browsersCount; i++)
            {
                string driverPath = Path.Combine(defaulBrowserPath + (i + 1));
                try
                {
                    browsers[i] = driverFactory.GetBrowser(driverPath);
                }
                catch (InvalidOperationException ex)
                {
                    throw new Exception("The driver was not started", ex);
                }
            }
        }

        public Browser GetBrowser()
        {
            lock (getBrowserLocker)
            {
                while (true)
                {
                    Browser browser = GetFreeDriver();

                    if (browser != null)
                    {
                        return browser;
                    }
                    else
                    {
                        Thread.Sleep(1000);
                    }
                }
            }
        }

        private Browser GetFreeDriver()
        {
            lock (getFreeDriverLocker)
            {
                for (int i = 0; i < browsers.Length; i++)
                {
                    if (browsers[i].IsFree)
                    {
                        browsers[i].IsFree = false;
                        return browsers[i];
                    }
                }
            }

            return null;
        }

        public bool HasFreeDriver()
        {
            return browsers.Any(c => c.IsFree);
        }

        public void FreeDriver(Browser browser)
        {
            lock (freeDriverLocker)
            {
                if (!browsers.Contains(browser))
                {
                    browser.Dispose();
                }
                for (int i = 0; i < browsers.Length; i++)
                {
                    if (browsers[i].Index == browser.Index)
                    {
                        browser.ResetTokens();
                        browsers[i].IsFree = true;
                    }
                    return;
                }
            }
        }

        public void DisposeBrowsers()
        {
            foreach (Browser browser in browsers)
            {
                browser.Dispose();
            }
        }

        public Browser GetAditionlBrowser()
        {
            return (browsers.Length > 1)
                ? GetBrowser()
                : driverFactory.GetBrowser($"{GetBaseDriverPath()}{browsers.Length + 1}");
        }

        private string GetBaseDriverPath()
        {
            return $"{Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName}/Drivers/driver";
        }

    }
}
