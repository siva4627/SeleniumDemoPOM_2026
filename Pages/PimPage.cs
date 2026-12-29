using Allure.Net.Commons;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;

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
        private By EmpNameTextBox = By.XPath("//label[text()='Employee Name'] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')]//input");
        private By SearchButton = By.XPath("//div[@class='oxd-form-actions']//*[@type='submit']");

        //Delete Employee locators
        public readonly By UserTable = By.XPath("//div[@class='oxd-table-body'] //div[@class='oxd-table-card']");
        private readonly By TrashCan = By.XPath(".//descendant::i[@class='oxd-icon bi-trash']");
        private readonly By Pencil = By.XPath(".//descendant::i[@class='oxd-icon bi-pencil-fill']");
        private readonly By DeleteHeader = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-modal-header']");
        private readonly By DeleteMessage = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-text-center-align']");
        private readonly By DeleteCancel = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' No, Cancel ')]");
        private readonly By DeleteConfirm = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' Yes, Delete ')]");
        private readonly By NextButton = By.XPath("//nav[@aria-label='Pagination Navigation']//i[@class='oxd-icon bi-chevron-right']");

        //Add employee
        private readonly By AddButton = By.XPath("//i[@class='oxd-icon bi-plus oxd-button-icon']");
        private readonly By AddForm = By.XPath("//div[@class='orangehrm-card-container']//*[text()='Add Employee']");
        private readonly By FirstName = By.XPath("//div[@class='orangehrm-employee-form']//*[@placeholder='First Name']");
        private readonly By MiddleName = By.XPath("//div[@class='orangehrm-employee-form']//*[@placeholder='Middle Name']");
        private readonly By LastName = By.XPath("//div[@class='orangehrm-employee-form']//*[@placeholder='Last Name']");
        private readonly By EmpId = By.XPath("//label[contains(., 'Employee Id')]//ancestor::div[contains(@class,'oxd-grid-item--gutters')]//input");
        private readonly By SaveButton = By.XPath("//div[@class='oxd-form-actions'] //button[@type='submit']");
        private readonly By FormSpinner = By.XPath("//div[@class='oxd-form-loader'] //div[@class='oxd-loading-spinner']");
        private readonly By FormLoader = By.XPath("//div[@class='oxd-form-loader']");
        private readonly By GetEmpName = By.XPath("//div[contains(@class, 'edit-employee-name')]");
        private readonly By AddAttachment = By.XPath("//*[contains(@class, 'oxd-button-icon')]");
        private readonly By Male = By.XPath("//div[contains(@class, '--gender-')]//descendant::label[text()='Male']//input");
        private readonly By EditEmployeeContent = By.XPath("//div[@class='orangehrm-edit-employee-content']");
        private readonly By EditEmployeeName = By.XPath("//div[@class='orangehrm-edit-employee-name']//h6");


        //Locators for toast message
        internal readonly By ToastMessage = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-message')]");
        internal readonly By ToastHeader = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-title')]");

        public By SearchEmployeenew(string username)
        {
            AllureApi.Step($"Search for user {username}");
            By expectedRow = By.XPath($"//div[@role='row'][.//div[@role='cell'][3][normalize-space()='{username}']]");

            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, UserTable);
            WaitHelper.WaitTableSpinnerToDisappear(DriverFactory.Driver);

            DriverFactory.Driver.FindElement(EmpNameTextBox).SendKeys(username);
            DriverFactory.Driver.FindElement(SearchButton).Click();

            // Give OrangeHRM a brief moment to start & finish the table loader
            WaitHelper.WaitTableSpinnerToDisappear(DriverFactory.Driver);

            var wait = new DefaultWait<IWebDriver>(DriverFactory.Driver)
            {
                Timeout = TimeSpan.FromSeconds(15),
                PollingInterval = TimeSpan.FromMilliseconds(250),
                Message = $"Timed out waiting for user '{username}' to appear in the list"
            };
            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );

            while (true)
            {
                // Re-fetch fresh rows from 'd' on every retry so a stale row never gets reused
                bool foundOnCurrentPage = wait.Until(d =>
                {
                    // Keep waiting while any table/form loading spinner is visible
                    if (d.FindElements(By.CssSelector("div.oxd-table-loader, div.oxd-loading-spinner")).Any(e => e.Displayed))
                        return false;

                    // Ensure "(X) Records Found" or "No Records Found" header is visible
                    var recordsLabel = d.FindElements(By.XPath("//div[@class='orangehrm-paper-container']//span[contains(., 'Found')]"));
                    if (!recordsLabel.Any(e => e.Displayed))
                        return false;

                    // Check if target user row exists directly in the fresh DOM
                    if (d.FindElements(expectedRow).Any(e => e.Displayed))
                        return true;

                    // If table rows are loaded (or "No Records Found") and user isn't on this page, stop polling this page
                    var rows = d.FindElements(UserTable);
                    if (rows.Count > 0 || recordsLabel.Any(e => e.Text.Contains("No Records", StringComparison.OrdinalIgnoreCase)))
                        return true;

                    return false;
                });

                // Re-verify on the settled DOM if the target row is on this page
                if (DriverFactory.Driver.FindElements(expectedRow).Any(e => e.Displayed))
                {
                    return expectedRow;
                }

                var nextPages = DriverFactory.Driver.FindElements(NextButton);
                if (!nextPages.Any())
                    break;

                nextPages[0].Click();
                WaitHelper.WaitTableSpinnerToDisappear(DriverFactory.Driver);
            }

            throw new Exception($"User '{username}' is not in the list");
        }

        public void SearchEmployee(string name)
        {
            if (WaitHelper.IsDisplayed(DriverFactory.Driver, UserTable, 10))
            {
                DriverFactory.Driver.FindElement(EmpNameTextBox).SendKeys(name);
                DriverFactory.Driver.FindElement(SearchButton).Click();
                if (WaitHelper.IsDisplayed(DriverFactory.Driver, UserTable, 10))
                {
                    var content = DriverFactory.Driver.FindElements(UserTable);
                    if (content.Count > 0)
                    {
                        Assert.That(true);
                    }
                    else
                    {
                        throw new Exception($"User {name} is not in the list");
                    }
                }
            }
        }

        public string AddEmployee()
        {
            DriverFactory.Driver.FindElement(AddButton).Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, AddForm);
            WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
            if (DriverFactory.Driver.FindElement(SaveButton).Displayed && DriverFactory.Driver.FindElement(SaveButton).Enabled)
            {
                var firstName = TestHelper.GetRandomString(8);
                var middleName = TestHelper.GetRandomString(8);
                var lastName = TestHelper.GetRandomString(8);
                DriverFactory.Driver.FindElement(FirstName).SendKeys(firstName);
                DriverFactory.Driver.FindElement(MiddleName).SendKeys(middleName);
                DriverFactory.Driver.FindElement(LastName).SendKeys(lastName);
                DriverFactory.Driver.FindElement(EmpId).Click();
                DriverFactory.Driver.FindElement(EmpId).SendKeys(Keys.Backspace);
                DriverFactory.Driver.FindElement(EmpId).SendKeys(TestHelper.GetRandomString(5));
                new Actions(DriverFactory.Driver)
                    .MoveToElement(DriverFactory.Driver.FindElement(SaveButton));
                DriverFactory.Driver.FindElement(SaveButton).Click();
                var empFullName = firstName + " " + middleName;
                return empFullName;
            }
            return null;
        }

        public void UpdateEmployee(string username)
        {
            SearchEmployee(username);
            if (DriverFactory.Driver.FindElements(Pencil).Count > 0)
            {
                DriverFactory.Driver.FindElement(Pencil).Click();
                WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
                WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, Male);
                if (DriverFactory.Driver.FindElement(Male).Displayed)
                {
                    new Actions(DriverFactory.Driver)
                    .MoveToElement(DriverFactory.Driver.FindElement(Male));
                    DriverFactory.Driver.FindElement(Male).Click();
                }
                DriverFactory.Driver.FindElement(SaveButton).Click();
            }
        }

        public void UpdateEmployeeNew(string username)
        {
            var row = SearchEmployeenew(username);
            DriverFactory.Driver.FindElement(row).FindElement(Pencil).Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, Male);
            WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
            if (DriverFactory.Driver.FindElement(Male).Displayed)
            {
                new Actions(DriverFactory.Driver)
                .MoveToElement(DriverFactory.Driver.FindElement(Male));
                DriverFactory.Driver.FindElement(Male).Click();
            }
            DriverFactory.Driver.FindElement(SaveButton).Click();
        }

        public void DeleteEmployee(string empname)
        {
            SearchEmployee(empname);
            if (DriverFactory.Driver.FindElements(TrashCan).Count > 0)
            {
                DriverFactory.Driver.FindElement(TrashCan).Click();
                DriverFactory.Driver.FindElement(DeleteConfirm).Click();
            }
        }

        public void DeleteEmployeeByRow(By row)
        {
            if (DriverFactory.Driver.FindElements(TrashCan).Count > 0)
            {
                DriverFactory.Driver.FindElement(row).FindElement(TrashCan).Click();
                DriverFactory.Driver.FindElement(DeleteConfirm).Click();
            }
        }

        public void DeleteEmployeeOld(string id)
        {
            //NavigateToPIMTabs(); // adding comment here to check the status
            var content = DriverFactory.Driver?.FindElements(UserTable);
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
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, UserTable);
            while (true)
            {
                var content = DriverFactory.Driver!.FindElements(UserTable);
                bool employeeFound = false;

                for (int i = 0; i < content.Count; i++)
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
                    break;
                }
                nextPages[0].Click();
            }
        }

        public IWebElement NavigateToPIMTabs()                                //This will navigate to EmployeeList tabs
        {
            var element = DriverFactory.Driver.FindElement(MenuItem("Employee List"));
            element.Click();
            return element;
        }

        public record GetEmployeeDetailsFromTable(string Id, string FirstName, string LastName, string JobTitile);
    }
}
