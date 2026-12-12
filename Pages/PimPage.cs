using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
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
        private readonly By UserTable = By.XPath("//div[@class='oxd-table-body'] //div[@class='oxd-table-card']");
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


        //Locators for toast message
        internal readonly By ToastMessage = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-message')]");
        internal readonly By ToastHeader = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-title')]");

        public void SearchEmployee(string name)
        {
            if (WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, UserTable).Displayed)
            {
                DriverFactory.Driver.FindElement(EmpNameTextBox).SendKeys(name);
                DriverFactory.Driver.FindElement(SearchButton).Click();
                WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, UserTable);
                IList<IWebElement> content = DriverFactory.Driver.FindElements(UserTable);
                if (content.Count > 0)
                {
                    var employeeDetails = new GetEmployeeDetailsFromTable(
                        Id: content[0].FindElement(By.XPath(".//div[@role='cell'][2]")).Text,
                        FirstName: content[0].FindElement(By.XPath(".//div[@role='cell'][3]")).Text,
                        LastName: content[0].FindElement(By.XPath(".//div[@role='cell'][4]")).Text,
                        JobTitile: content[0].FindElement(By.XPath(".//div[@role='cell'][5]")).Text
                        );
                    Assert.That(true);
                    Console.WriteLine("id = {0} firstname = {1} lastname = {2}, title = {3}", employeeDetails.Id, employeeDetails.FirstName,
                        employeeDetails.LastName, employeeDetails.JobTitile);
                }
                else
                {
                    throw new Exception($"User {name} is not in the list");
                }
            }
        }

        public string AddEmployee()
        {
            DriverFactory.Driver.FindElement(AddButton).Click();
            WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, AddForm);
            var firstName = Guid.NewGuid().ToString("N")[..6];
            var lastName = Guid.NewGuid().ToString("N")[..6];
            DriverFactory.Driver.FindElement(FirstName).SendKeys(firstName);
            DriverFactory.Driver.FindElement(MiddleName).SendKeys(Guid.NewGuid().ToString("N")[..6]);
            DriverFactory.Driver.FindElement(LastName).SendKeys(lastName);
            DriverFactory.Driver.FindElement(EmpId).SendKeys(Guid.NewGuid().ToString("N")[..6]);
            DriverFactory.Driver.FindElement(SaveButton).Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, ToastHeader);

            //WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver, FormSpinner);
            //WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, AddAttachment);
            //var empName = DriverFactory.Driver.FindElement(GetEmpName).Text;
            var empFullName = firstName + " " + lastName;
            return empFullName;
        }

        public void UpdateEmployee(string username)
        {
            SearchEmployee(username);
            if (DriverFactory.Driver.FindElements(Pencil).Count > 0)
            {
                DriverFactory.Driver.FindElement(Pencil).Click();
                WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
                //WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, FormSpinner);
                //WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
                if (DriverFactory.Driver.FindElement(Male).Displayed)
                {
                    new Actions(DriverFactory.Driver)
                    .MoveToElement(DriverFactory.Driver.FindElement(Male));
                    DriverFactory.Driver.FindElement(Male).Click();
                }
                DriverFactory.Driver.FindElement(SaveButton).Click();
                WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, ToastMessage);
            }
        }

        public void DeleteEmployee(string empname)
        {
            SearchEmployee(empname);
            if (DriverFactory.Driver.FindElements(TrashCan).Count > 0)
            {
                DriverFactory.Driver.FindElement(TrashCan).Click();
                DriverFactory.Driver.FindElement(DeleteConfirm).Click();
                WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, ToastMessage);
            }
        }

        public void DeleteEmployeeOld(string id)
        {
            //NavigateToPIMTabs();
            IList<IWebElement> content = DriverFactory.Driver?.FindElements(UserTable);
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
                IList<IWebElement> content = DriverFactory.Driver!.FindElements(UserTable);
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
                    Console.WriteLine($"Employee {id} not found.");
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
