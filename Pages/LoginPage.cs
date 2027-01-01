using OpenQA.Selenium;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver driver)
            : base(driver)
        {

        }
        //Locators for the login page
        private readonly By Username = By.CssSelector("[name='username']");
        private readonly By Password = By.CssSelector("[name='password']");
        private readonly By LoginButton = By.CssSelector("[type='submit']");
        internal readonly By Dashboard = By.XPath("//div[@class='oxd-topbar-header-title']");
        private readonly By useraName = By.ClassName("oxd-userdropdown-name");

        public string Login()
        {
            DriverFactory.Driver.FindElement(Username).SendKeys("Admin");
            DriverFactory.Driver.FindElement(Password).SendKeys("admin123");
            DriverFactory.Driver.FindElement(LoginButton).Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, Dashboard);
            return GetLoggedinUserName();
        }

        public string Login(string usernaem, string pwd)
        {
            DriverFactory.Driver!.FindElement(Username).SendKeys(usernaem);
            DriverFactory.Driver.FindElement(Password).SendKeys(pwd);
            DriverFactory.Driver.FindElement(LoginButton).Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, Dashboard);
            return GetLoggedinUserName();
        }

        public string GetLoggedinUserName()
        {
            return DriverFactory.Driver.FindElement(useraName).Text;
        }
    }
}