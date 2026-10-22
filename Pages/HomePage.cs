using NPOI.SS.Formula.Functions;
using OpenQA.Selenium;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public void ExpandSidePanel()
        {
            var status = DriverFactory.Driver.FindElement(By.XPath("//button[contains(@class, ' oxd-main-menu-button')] //preceding-sibling::input")).GetAttribute("class");
            if(status != "oxd-input oxd-input--active")
            {
                DriverFactory.Driver.FindElement(By.XPath("//*[@class='oxd-icon bi-chevron-right']")).Click();
            }
        }
        public void CollapseSidePanel()
        {
            var status = DriverFactory.Driver.FindElement(By.XPath("//button[contains(@class, ' oxd-main-menu-button')] //preceding-sibling::input")).GetAttribute("class");
            if (status == "oxd-input oxd-input--active")
            {
                DriverFactory.Driver.FindElement(By.XPath("//*[@class='oxd-icon bi-chevron-left']")).Click();
            }
        }

        public void NavigateTo(Leftmenuitem menu)
        {
            DriverFactory.Driver.FindElement(By.XPath($"//a//span[text()='{menu}']")).Click();
            var loctor = By.XPath($"//div[@class='oxd-topbar-header']//h6[contains(., '{menu}')]");
            WaitaHelper.WaitUntilElementVisible(DriverFactory.Driver, loctor);
        }

        //suppose to go in admin page
        public IWebElement NavigateToAdminTabs()                                //This will navigate to UserManagement tabs
        {
            //clicks from body 
            var element = DriverFactory.Driver.FindElement(By.XPath("//nav[@class='oxd-topbar-body-nav'] //*[contains(text(), 'User Management')]"));
            element.Click();
            return element;
        }

        //Navigates to user managemenet -> users then find a record and view / delete 
        public void DeleteUser()
        {
            var element = NavigateToAdminTabs();
            element.FindElement(By.XPath("//following-sibling::ul//li[contains(., 'Users')]")).Click();
            //get the table of content 
            //var content = DriverFactory.Driver.FindElement(By.XPath("//div[@class='oxd-table-card'][3] //div[@role='cell'][2]"));
            //Console.WriteLine(content.Text);
            var content = DriverFactory.Driver.FindElements(By.XPath("//div[@class='oxd-table-card']"));
            IWebElement? output = null;
            for(int i = 0; i <= content.Count; i++)
            {
               output = content[i].FindElement(By.XPath("//div[@role='cell'][2]"));
                if (output.Text == "@_Preeti")
                    break;
            }
            IWebElement row = output.FindElement(By.XPath("//ancestor::div[@class='oxd-table-card']"));
        }

        public void NavigateTo(string leftMenu)
        {
            switch (leftMenu)
            {
                case "Admin":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Claim']")).Click();
                    break;
                case "PIM":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='PIM']")).Click();
                    break;
                case "Leave":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Leave']")).Click();
                    break;
                case "Time":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Time']")).Click();
                    break;
                case "Recruitment":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Recruitment']")).Click();
                    break;
                case "My Info":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='My Info']")).Click();
                    break;
                case "Performance":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Performance']")).Click();
                    break;
                case "Dashboard":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Dashboard']")).Click();
                    break;
                case "Directory":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Directory']")).Click();
                    break;
                case "Maintenance":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Maintenance']")).Click();
                    break;
                case "Claim":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Claim']")).Click();
                    break;
                case "Buzz":
                    DriverFactory.Driver.FindElement(By.XPath("//a//span[text()='Buzz']")).Click();
                    break;
                default:
                    throw new Exception("Invalid menu item");
            }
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
