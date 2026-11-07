using NPOI.SS.Formula.Functions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Org.BouncyCastle.Security;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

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
        
        public void ExpandSidePanel()
        {
            var status = DriverFactory.Driver.FindElement(ToggleStatus).GetAttribute("class");
            if(status != "oxd-input oxd-input--active")
            {
                DriverFactory.Driver.FindElement(ExpandToggle).Click();
            }
        }
        public void CollapseSidePanel()
        {
            var status = DriverFactory.Driver.FindElement(ToggleStatus).GetAttribute("class");
            if (status == "oxd-input oxd-input--active")
            {
                DriverFactory.Driver.FindElement(CollapseToggle).Click();
            }
        }

        public void NavigateTo(Leftmenuitem menu)
        {
            DriverFactory.Driver.FindElement(LeftMenuItems(menu.ToString())).Click();
            var loctor = MenuHeader(menu.ToString());
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, loctor);
        }
        
        public void LogOut()
        {
            DriverFactory.Driver.FindElement(UserDropdown).Click();
            WebDriverWait wait = new WebDriverWait(DriverFactory.Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElements(DropdownOptions).Count() > 0);
            DriverFactory.Driver.FindElement(LogoutButton).Click();
            wait.Until(d => d.FindElement(LoginButton));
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
