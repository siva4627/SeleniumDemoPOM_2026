using NPOI.SS.UserModel;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IWebDriver driver)
            : base(driver)
        {

        }
        //Locators for the left menu items
        private readonly By ToggleStatus = By.XPath("//button[contains(@class, ' oxd-main-menu-button')] //preceding-sibling::input");
        private readonly By ExpandToggle = By.XPath("//*[@class='oxd-icon bi-chevron-right']");
        private readonly By CollapseToggle = By.XPath("//*[@class='oxd-icon bi-chevron-left']");
        private By LeftMenuItems(string menu) => By.XPath($"//a//span[text()='{menu}']");
        private By MenuHeader(string menu) => By.XPath($"//div[@class='oxd-topbar-header']//h6[contains(., '{menu}')]");
        private readonly By UserDropdown = By.XPath("//li[@class='oxd-userdropdown']");
        private readonly By DropdownOptions = By.XPath("//ul[@role='menu'] //li");
        private readonly By LogoutButton = By.XPath("//*[text()='Logout']");
        private readonly By LoginButton = By.CssSelector("[type='submit']");
        internal readonly By footer = By.CssSelector("[class='oxd-layout-footer']");

        public void ExpandSidePanel()
        {
            var status = DriverFactory.Driver!.FindElement(ToggleStatus).GetAttribute("class");
            if (status != "oxd-input oxd-input--active")
            {
                DriverFactory.Driver.FindElement(ExpandToggle).Click();
            }
        }
        public void CollapseSidePanel()
        {
            var status = DriverFactory.Driver!.FindElement(ToggleStatus).GetAttribute("class");
            if (status == "oxd-input oxd-input--active")
            {
                DriverFactory.Driver.FindElement(CollapseToggle).Click();
            }
        }

        public void NavigateTo(Leftmenuitem menu)
        {
            DriverFactory.Driver?.FindElement(LeftMenuItems(menu.ToString())).Click();
            //WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
            //WaitHelper.WaitTableSpinnerToDisappear(DriverFactory.Driver);
            var loctor = MenuHeader(menu.ToString());
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, loctor);
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, footer);
        }

        public void LogOut()
        {
            WebDriverWait wait = new WebDriverWait(DriverFactory.Driver!, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(UserDropdown)).Click();
            wait.Until(d => d.FindElements(DropdownOptions).Count() > 0);
            DriverFactory.Driver.FindElement(LogoutButton).Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, LoginButton);
        }

        public enum Leftmenuitem
        {
            Admin,
            PIM,
            Leave,
            Time,
            Recruitment,
            MyInfo,
            Performance,
            Dashboard,
            Directory,
            Maintenance,
            Claim,
            Buzz
        }
    }
}
