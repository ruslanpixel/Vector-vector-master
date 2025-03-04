using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using MeisterSoft.Vector.Autotests.PageObjects.Panels;
using MeisterSoft.Vector.Autotests.Tools.Browsers;
using MeisterSoft.Vector.Autotests.Tools.Auth.Enums;
using MeisterSoft.Vector.Autotests.Tools.Auth;
using MeisterSoft.Vector.Autotests.Tools.Logging;
using MeisterSoft.Vector.Autotests.Tools.Helpers;
using MeisterSoft.Vector.Autotests.Tools.TestsModelsManagement.CleanUp;
using System.Threading.Tasks;

[assembly: Parallelize(Workers = 1, Scope = ExecutionScope.MethodLevel)]
namespace MeisterSoft.Vector.Autotests.Tests.Common
{
    [TestClass]
    public abstract class TestsBase
    {
        private const int browserCount = 1;

        protected Browser browser;

        private object waitBrowserLocker = new object();

        protected IWebDriver driver => browser.WebDriver;

        protected VectorRole VectorRole; 

        public TestContext TestContext { get; set; }

        protected NavigationPanel navigationPanel;

        protected ModelsStorage modelsStorage = new ModelsStorage();

        protected void AuthorizeThrougApiAs(VectorRole role)
        {
            VectorRole = role;
            browser = new AuthManager().AuthorizeThrougApiAs(browser, role).GetAwaiter().GetResult();
            navigationPanel = new NavigationPanel(driver);
        }

        [AssemblyInitialize()]
        public static void GlobalSetup(TestContext testContext)
        {
            //Временно задается вручную, позже будет получаться из ENV-перменных
            DriverPool.Instance.Initialize(browserCount);
            LogManager.Instance.LogTestRunStart();
        }
        [TestInitialize()]
        public virtual void TestSetup()
        {
            lock (waitBrowserLocker)
            {
                browser = DriverPool.Instance.GetBrowser();
            }
            LogManager.Instance.LogTestStart(TestContext.TestName);
        }

        [TestCleanup()]
        public virtual async Task TestTeardown()
        {
            LogManager.Instance.LogTestFinishing(TestContext.TestName, TestContext.CurrentTestOutcome.ToString());

            if (TestContext.CurrentTestOutcome != UnitTestOutcome.Passed)
            {
                LogManager.Instance.SaveTestEndingScreenshot(ScreenshotHelper.GetScreenshot(driver), TestContext.TestName);
            }

            await modelsStorage.ClearModels();

            DriverPool.Instance.FreeDriver(browser);
        }

        [AssemblyCleanup()]
        public static void GlobalTearDown()
        {
            DriverPool.Instance.DisposeBrowsers();
            LogManager.Instance.CleanTargetFolder();
        }

        protected Browser GetAditionalBrowser() => GetAditionalBrowser(VectorRole); 
  

        protected Browser GetAditionalBrowser(VectorRole VectorRole)
        {
            return new AuthManager()
                .AuthorizeThrougApiAs(DriverPool.Instance.GetAditionlBrowser(), VectorRole)
                .GetAwaiter()
                .GetResult();
        }

        protected void FreeAditionalBrowser(Browser aditionalBrowser)
        {
            DriverPool.Instance.FreeDriver(aditionalBrowser);
        }

        protected void WaitInMilliseconds(int milliseconds)
        {
            System.Threading.Thread.Sleep(milliseconds);
        }
    }
}
