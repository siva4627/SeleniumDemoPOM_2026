using NPOI.OpenXml4Net.Exceptions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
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
    public class AdminPage : BasePage
    {
        public AdminPage(IWebDriver driver)
            : base(driver)
        {

        }
        //Locator for the Admin page
        private By MenuItem(string name) => By.XPath($"//nav[@class='oxd-topbar-body-nav'] //*[contains(text(), '{name}')]");
        private readonly By Add = By.XPath("//i[@class='oxd-icon bi-plus oxd-button-icon']");
        //Locator for Add user widgets
        private readonly By BaseAdminElement = By.XPath("//label[contains(text(), 'User Role')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')]");
        private readonly By RoleDropdown = By.XPath("//label[contains(text(), 'User Role')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::i");
        private readonly By EmployeeName = By.XPath("//label[contains(text(), 'Employee Name')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By StatusDropdown = By.XPath("//label[contains(text(), 'Status')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::i");
        private readonly By Username = By.XPath("//label[contains(text(), 'Username')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By Password = By.XPath("//label[(text()='Password')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By ConfirmPassword = By.XPath("//label[(text()='Confirm Password')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By CancelButton = By.XPath("//div[@class='oxd-form-actions'] //button[@type='button']");
        private readonly By SaveButton = By.XPath("//div[@class='oxd-form-actions'] //button[@type='submit']");
        private readonly By FormSpinner = By.XPath("//div[@class='oxd-form-loader'] //div[@class='oxd-loading-spinner']");
        //Locators for delete user 
        private readonly By UserTable = By.XPath("//div[@class='oxd-table-body'] //div[@class='oxd-table-card']");
        private readonly By TrashCan = By.XPath(".//descendant::i[@class='oxd-icon bi-trash']");
        private readonly By DeleteHeader = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-modal-header']");
        private readonly By DeleteMessage = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-text-center-align']");
        private readonly By DeleteCancel = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' No, Cancel ')]");
        private readonly By DeleteConfirm = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' Yes, Delete ')]");
        //Locators for toast message
        private readonly By ToastMessage = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-message')]");
        private readonly By ToastHeader = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-title')]");

        public IWebElement NavigateToAdminTabs()
        {
            var element = DriverFactory.Driver.FindElement(MenuItem("User Management"));
            element.Click();
            return element;
        }

        public string AddNewUser()
        {
            var menu = NavigateToAdminTabs();
            menu.FindElement(By.XPath("//following-sibling::ul//li[contains(., 'Users')]")).Click();
            DriverFactory.Driver.FindElement(Add).Click();
            DriverFactory.Driver.FindElement(RoleDropdown).Click();
            DriverFactory.Driver.FindElement(By.XPath("//div[@role='listbox']//span[normalize-space()='Admin']")).Click();
            DriverFactory.Driver.FindElement(StatusDropdown).Click();
            DriverFactory.Driver.FindElement(By.XPath("//div[@role='listbox']//span[normalize-space()='Enabled']")).Click();
            var name = Guid.NewGuid().ToString();
            DriverFactory.Driver.FindElement(Username).SendKeys(name);
            DriverFactory.Driver.FindElement(Password).SendKeys("siva1234");
            DriverFactory.Driver.FindElement(ConfirmPassword).SendKeys("siva1234");
            DriverFactory.Driver.FindElement(EmployeeName).SendKeys("a");
            var wait = new WebDriverWait(DriverFactory.Driver, TimeSpan.FromSeconds(10));
            wait.Until(driver =>
                driver.FindElements(By.XPath("//div[@role='listbox']//span")).Count > 0);
            new Actions(DriverFactory.Driver)
                .SendKeys(Keys.ArrowDown)
                .SendKeys(Keys.Enter)
                .Perform();
            DriverFactory.Driver.FindElement(SaveButton).Click();
            Console.WriteLine(TestHelper.GetToast(DriverFactory.Driver, ToastMessage));
            Console.WriteLine(TestHelper.GetToast(DriverFactory.Driver, ToastHeader));
            WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver, FormSpinner);
            return name;
        }
        public void DeleteUser(string name)
        {
            var element = NavigateToAdminTabs();
            element.FindElement(By.XPath("//following-sibling::ul//li[contains(., 'Users')]")).Click();
            IList<IWebElement> content = DriverFactory.Driver.FindElements(UserTable);
            for (int i = 0; i < content.Count; i++)
            {
                var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));  //. is very important and ./(Immediate child) vs .//(Children, grandchildren, great-grandchildren, etc.)
                if (row.Text == name)
                {
                    var delete = row.FindElement(By.XPath(".//ancestor::div[@class='oxd-table-card']"));
                    delete.FindElement(TrashCan).Click();
                    DriverFactory.Driver.FindElement(DeleteConfirm).Click();
                    break;
                }
            }
        }
    }
}
