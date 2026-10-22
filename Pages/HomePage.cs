using NPOI.SS.Formula.Functions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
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
    
            IList<IWebElement> content = DriverFactory.Driver.FindElements(By.XPath("//div[@class='oxd-table-card']"));
            Console.WriteLine(content.Count);
            var check = DriverFactory.Driver.FindElement(By.XPath("//div[@class='oxd-table-card'][7] //div[@role='cell'][2]"));
            Console.WriteLine(check.Text);
            for (int i = 0; i < content.Count; i++)
            {
                //Console.WriteLine(content[i].FindElement(By.XPath(".//div[@role='cell'][2]")).Text);
                var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));  //. is very important and ./(Immediate child) vs .//(Children, grandchildren, great-grandchildren, etc.)
                if (row.Text != "FMLName") 
                    continue;
                var delete = row.FindElement(By.XPath(".//ancestor::div[@class='oxd-table-card']"));
                delete.FindElement(By.XPath(".//descendant::i[@class='oxd-icon bi-trash']")).Click();
                var header = DriverFactory.Driver.FindElement(By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-modal-header']"));
                var message = DriverFactory.Driver.FindElement(By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-text-center-align']"));
                var cancel = DriverFactory.Driver.FindElement(By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' No, Cancel ')]"));
                var del = DriverFactory.Driver.FindElement(By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' Yes, Delete ')]"));
                Console.WriteLine(header.Text);
                Console.WriteLine(message.Text);
                Console.WriteLine(cancel.Text);
                Console.WriteLine(del.Text);
            }
        }

        public void AddNewUser()
        {
            var element = NavigateToAdminTabs();
            element.FindElement(By.XPath("//following-sibling::ul//li[contains(., 'Users')]")).Click();
            var add = DriverFactory.Driver.FindElement(By.XPath("//i[@class='oxd-icon bi-plus oxd-button-icon']"));
            add.Click();
            //web elements 
            
            var role = DriverFactory.Driver.FindElement(By.XPath("//label[contains(text(), 'User Role')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::i"));
            var empName = DriverFactory.Driver.FindElement(By.XPath("//label[contains(text(), 'Employee Name')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input"));
            var status = DriverFactory.Driver.FindElement(By.XPath("//label[contains(text(), 'Status')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::i"));
            var username = DriverFactory.Driver.FindElement(By.XPath("//label[contains(text(), 'Username')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input"));
            var password = DriverFactory.Driver.FindElement(By.XPath("//label[(text()='Password')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input"));
            var confirm = DriverFactory.Driver.FindElement(By.XPath("//label[(text()='Confirm Password')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input"));
            var cancel = DriverFactory.Driver.FindElement(By.XPath("//div[@class='oxd-form-actions'] //button[@type='button']"));
            var save = DriverFactory.Driver.FindElement(By.XPath("//div[@class='oxd-form-actions'] //button[@type='submit']"));
            
            role.Click();
            DriverFactory.Driver.FindElement(By.XPath("//div[@role='listbox']//span[normalize-space()='Admin']")).Click();
            status.Click();
            DriverFactory.Driver.FindElement(By.XPath("//div[@role='listbox']//span[normalize-space()='Enabled']")).Click();
            username.SendKeys(Guid.NewGuid().ToString());
            password.SendKeys("siva1234");
            confirm.SendKeys("siva1234");
            
            Actions action = new Actions(DriverFactory.Driver);
            empName.Click();
            empName.SendKeys("a");
            WaitaHelper.ExplicitWait(DriverFactory.Driver, 10);
            action.SendKeys(Keys.ArrowDown)
                .SendKeys(Keys.ArrowDown)
                .SendKeys(Keys.Enter)
                .Perform();

            save.Click();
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
