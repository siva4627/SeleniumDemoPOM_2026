using OpenQA.Selenium;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver driver)
            : base(driver)
        {

        }

        public void Login()
        {
            //DriverFactory.Driver.Navigate().GoToUrl("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            DriverFactory.Driver.FindElement(By.CssSelector("[placeholder='Username']")).SendKeys("Admin");
            DriverFactory.Driver.FindElement(By.CssSelector("[placeholder='Password1']")).SendKeys("admin123");
            DriverFactory.Driver.FindElement(By.CssSelector("[type='submit']")).Click();
        }

        public void Login(string usernaem, string pwd)
        {
            //DriverFactory.Driver.Navigate().GoToUrl("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            DriverFactory.Driver.FindElement(By.CssSelector("[placeholder='Username']")).SendKeys(usernaem);
            DriverFactory.Driver.FindElement(By.CssSelector("[placeholder='Password']")).SendKeys(pwd);
            DriverFactory.Driver.FindElement(By.CssSelector("[type='submit']")).Click();
        }
        public string GetTitle()
        {
            return DriverFactory.Driver.Title;
        }
    }
}