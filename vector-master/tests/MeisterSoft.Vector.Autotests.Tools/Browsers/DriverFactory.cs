using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using System;

namespace MeisterSoft.Vector.Autotests.Tools.Browsers
{
    public class DriverFactory
    {

        private const string disabeExtensionsForBorwser = "--disable-extensions";
        private const string ignoreCertificateForBorwser = "--ignore-certificate-errors";
        private const string noSandboxForBorwser = "--no-sandbox";
        private const string autoOpenDevToolsForBorwser = "--auto-open-devtools-for-tabs";

        public Browser GetBrowser(string driverPath = null)
        {
            return new Browser(GetDriverForDebug(driverPath));
        }

        private IWebDriver GetDriverForDebug(string driverPath)
        {
            try
            {
                IWebDriver driver;
                DriverOptions options;
                DriverService service;

                string browserType = Environment.GetEnvironmentVariable("TESTS_Browser", EnvironmentVariableTarget.User);

                if (browserType == null || browserType.Contains("Chrome"))
                {
                    options = GetChromeOptions();
                    service = ChromeDriverService.CreateDefaultService(driverPath);
                    driver = new ChromeDriver(service as ChromeDriverService, options as ChromeOptions);
                }
                else if (browserType.Contains("Firefox"))
                {
                    options = GetFirefoxOptions();
                    service = FirefoxDriverService.CreateDefaultService(driverPath);
                    (service as FirefoxDriverService).Host = "::1";
                    driver = new FirefoxDriver(service as FirefoxDriverService, options as FirefoxOptions);
                }
                else
                {
                    throw new DriverServiceNotFoundException($"No option for '{browserType}' is defined.");
                }

                service.HideCommandPromptWindow = true;
                driver.Manage().Window.Maximize();

                return driver;
            }
            catch (DriverServiceNotFoundException ex)
            {
                throw ex;
            }
        }

        private ChromeOptions GetChromeOptions()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument(disabeExtensionsForBorwser);
            options.AddArgument(ignoreCertificateForBorwser);
            options.AddArgument(noSandboxForBorwser);
            return options;
        }

        private FirefoxOptions GetFirefoxOptions()
        {
            FirefoxOptions options = new FirefoxOptions();
            options.AddArgument(disabeExtensionsForBorwser);
            options.AddArgument(ignoreCertificateForBorwser);
            options.AddArgument(noSandboxForBorwser);
            return options;
        }

    }
}
