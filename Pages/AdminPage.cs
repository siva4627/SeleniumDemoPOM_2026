using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;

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
        private readonly By AddUserForm = By.XPath("//*[text()='Add User']");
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
        private readonly By NextButton = By.XPath("//nav[@aria-label='Pagination Navigation']//i[@class='oxd-icon bi-chevron-right']");

        public IWebElement NavigateToAdminTabs()
        {
            var element = DriverFactory.Driver.FindElement(MenuItem("User Management"));
            element.Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, Add);
            return element;
        }

        public string AddNewUser()
        {
            WaitHelper.WaitAndClick(DriverFactory.Driver, Add);
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, AddUserForm);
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
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, FormSpinner);
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, ToastMessage);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, ToastMessage), Is.EqualTo("Successfully Saved"));
            });
            WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver, FormSpinner);
            return name;
        }

        public void DeleteUser(string name)
        {
            //NavigateToAdminTabs();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, UserTable);
            while (true)
            {
                IList<IWebElement> content = DriverFactory.Driver!.FindElements(UserTable);
                bool employeeFound = false;

                for (int i = 0; i < content.Count; i++)
                {
                    var row = content[i].FindElement(By.XPath(".//div[@role='cell'][2]"));
                    if (row.Text == name)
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
                    Console.WriteLine($"Employee {name} not found.");
                    break;
                }
                nextPages[0].Click();
            }
        }
    }
}
