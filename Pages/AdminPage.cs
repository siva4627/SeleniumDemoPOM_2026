using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Selenium_POM_2026.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Pages
{
    public class AdminPage : HomePage
    {
        public AdminPage(IWebDriver driver)
            : base(driver)
        {

        }
        public IWebElement NavigateToAdminTabs()                                //This will navigate to UserManagement tabs
        {
            //clicks from body 
            var element = DriverFactory.Driver.FindElement(By.XPath("//nav[@class='oxd-topbar-body-nav'] //*[contains(text(), 'User Management')]"));
            element.Click();
            return element;
        }

        //Navigates to user managemenet -> users then find a record and view / delete 
        public void DeleteUser(string name)
        {
            var element = NavigateToAdminTabs();
            element.FindElement(By.XPath("//following-sibling::ul//li[contains(., 'Users')]")).Click();

            IList<IWebElement> content = DriverFactory.Driver.FindElements(By.XPath("//div[@class='oxd-table-card']"));
            Console.WriteLine(content.Count);
            for (int i = 0; i <= content.Count; i++)
            {
                //. is very important and ./(Immediate child) vs .//(Children, grandchildren, great-grandchildren, etc.)
                var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));
                if (row.Text == name)
                {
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
                    del.Click();
                    break;
                }
            }
        }

        public string AddNewUser()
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
            var name = Guid.NewGuid().ToString();
            username.SendKeys(name);
            password.SendKeys("siva1234");
            confirm.SendKeys("siva1234");
            //One way of doing it 
            /*new Actions(DriverFactory.Driver)
                .Click(empName)
                .SendKeys("a")
                .Pause(TimeSpan.FromSeconds(10))
                .SendKeys(Keys.ArrowDown)
                .SendKeys(Keys.ArrowDown)
                .SendKeys(Keys.Enter)
                .Perform();
            // To wait unitl listbox visible */
            empName.SendKeys("a");
            var wait = new WebDriverWait(DriverFactory.Driver, TimeSpan.FromSeconds(10));
            wait.Until(driver =>
                driver.FindElements(By.XPath("//div[@role='listbox']//span")).Count > 0);
            new Actions(DriverFactory.Driver)
                .SendKeys(Keys.ArrowDown)
                .SendKeys(Keys.Enter)
                .Perform();
            save.Click();
            return name;
        }
    }
}
