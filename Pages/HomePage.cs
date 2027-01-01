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
        internal readonly By LoginButton = By.CssSelector("[type='submit']");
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
            var loctor = MenuHeader(menu.ToString());
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, loctor);
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, footer);
        }

        public void LogOut()
        {
            WebDriverWait wait = new WebDriverWait(DriverFactory.Driver, TimeSpan.FromSeconds(10))
            {
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };
            wait.Until(driver =>
            {
                if (!driver.FindElements(UserDropdown).Any(UserDropdown => UserDropdown.Displayed))
                {
                    return false;
                }
                driver.FindElement(UserDropdown).Click();
                var options = driver.FindElements(DropdownOptions);
                foreach (var option in options)
                {
                    if (option.Text == "Logout")
                    {
                        option.Click();
                        break;
                    }
                }
                return true;
            });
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
