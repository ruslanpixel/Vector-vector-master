using MeisterSoft.Vector.Autotests.PageObjects.Common;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.PageObjects.ModalPages
{
    public class EditProjectModalPage : PageObjectBase
    {

        private const string selfTag = ".mat-dialog-container";
        private const string addDocumentButtonTag = "app-drop-area";

        public EditProjectModalPage(IWebDriver webDriver) : base(webDriver)
        {
            Wait(selfTag);
        }


    }
}
