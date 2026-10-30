using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026
{
    public class PimPage : BasePage
    {
        public PimPage(IWebDriver driver)
            : base(driver)
        {
        }

        public IWebElement NavigateToPIMTabs()                                //This will navigate to EmployeeList tabs
        {
            var element = DriverFactory.Driver.FindElement(By.XPath("//nav[@class='oxd-topbar-body-nav'] //*[contains(text(), 'Employee List')]"));
            element.Click();
            return element;
        }

        public void DeleteEmployee(string id)
        {
            var element = NavigateToPIMTabs();
            IList<IWebElement> content = DriverFactory.Driver.FindElements(By.XPath("//div[@class='oxd-table-card']"));
            Console.WriteLine(content.Count);
            for (int i = 0; i < content.Count; i++)
            {
                //. is very important and ./(Immediate child) vs .//(Children, grandchildren, great-grandchildren, etc.)
                var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));
                if (row.Text == id)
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
        public void CopilotDelete(string id)
        {
            var element = NavigateToPIMTabs();
            By nextButton = By.XPath("//nav[@aria-label='Pagination Navigation']//i[@class='oxd-icon bi-chevron-right']");
            while (true)
            {
                IList<IWebElement> content = DriverFactory.Driver.FindElements(By.XPath("//div[@class='oxd-table-card']"));
                bool employeeFound = false;

                for(int i = 0; i < content.Count; i++)
                {
                    var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));
                    if (row.Text == id)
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
                        employeeFound = true;
                        break;
                    }
                }
                if (employeeFound)
                    break;

                var nextPages = DriverFactory.Driver.FindElements(nextButton);

                if (!nextPages.Any())
                {
                    Console.WriteLine($"Employee {id} not found.");
                    break;
                }
                nextPages[0].Click();
            }
        }
    }
}
