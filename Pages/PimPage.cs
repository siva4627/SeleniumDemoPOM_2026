using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;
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
        //Locators for the PIM page
        private By MenuItem(string menu) => By.XPath($"//nav[@class='oxd-topbar-body-nav'] //*[contains(text(), '{menu}')]");
        //Delete Employee locators
        private readonly By UserTable = By.XPath("//div[@class='oxd-table-body'] //div[@class='oxd-table-card']");
        private readonly By TrashCan = By.XPath(".//descendant::i[@class='oxd-icon bi-trash']");
        private readonly By DeleteHeader = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-modal-header']");
        private readonly By DeleteMessage = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-text-center-align']");
        private readonly By DeleteCancel = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' No, Cancel ')]");
        private readonly By DeleteConfirm = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' Yes, Delete ')]");
        private readonly By NextButton = By.XPath("//nav[@aria-label='Pagination Navigation']//i[@class='oxd-icon bi-chevron-right']");

        public IWebElement NavigateToPIMTabs()                                //This will navigate to EmployeeList tabs
        {
            var element = DriverFactory.Driver.FindElement(MenuItem("Employee List"));
            element.Click();
            return element;
        }

        public void DeleteEmployee(string id)
        {
            NavigateToPIMTabs();
            IList<IWebElement> content = DriverFactory.Driver.FindElements(UserTable);
            for (int i = 0; i < content.Count; i++)
            {
                //. is very important and ./(Immediate child) vs .//(Children, grandchildren, great-grandchildren, etc.)
                var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));
                if (row.Text == id)
                {
                    var delete = row.FindElement(By.XPath(".//ancestor::div[@class='oxd-table-card']"));
                    delete.FindElement(TrashCan).Click();
                    DriverFactory.Driver.FindElement(DeleteConfirm).Click();
                    break;
                }
            }
        }
        public void CopilotDelete(string id)
        {
            NavigateToPIMTabs();
            while (true)
            {
                IList<IWebElement> content = DriverFactory.Driver.FindElements(UserTable);
                bool employeeFound = false;

                for(int i = 0; i < content.Count; i++)
                {
                    var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));
                    if (row.Text == id)
                    {
                        var delete = row.FindElement(By.XPath(".//ancestor::div[@class='oxd-table-card']"));
                        WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, TrashCan);
                        delete.FindElement(TrashCan).Click();
                        DriverFactory.Driver.FindElement(DeleteConfirm).Click();
                        employeeFound = true;
                        break;
                    }
                }
                if (employeeFound)
                    break;

                var nextPages = DriverFactory.Driver.FindElements(NextButton);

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
