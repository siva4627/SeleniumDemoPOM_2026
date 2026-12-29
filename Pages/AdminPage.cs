using Allure.Net.Commons;
using OpenQA.Selenium;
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
        private readonly By UserNameTextBox = By.XPath("//form[@class='oxd-form']//descendant::input");
        private readonly By SearchButton = By.XPath("//div[@class='oxd-form-actions']//*[@type='submit']");
        private By ListBox(string value) => By.XPath($"//div[@role='listbox']//div[@role='option'][normalize-space()='{value}']");
        private By MenuItem(string name) => By.XPath($"//nav[@class='oxd-topbar-body-nav'] //*[contains(text(), '{name}')]");
        private readonly By Add = By.XPath("//i[@class='oxd-icon bi-plus oxd-button-icon']");
        //Locator for Add user widgets
        private readonly By AddUserForm = By.XPath("//*[text()='Add User']");
        private readonly By EditUserForm = By.XPath("//*[text()='Edit User']");
        private readonly By UserCreationValues = By.XPath("//div[@class='orangehrm-card-container']//*[contains(@class, '--active')]");
        private readonly By BaseAdminElement = By.XPath("//label[contains(text(), 'User Role')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')]");
        private readonly By RoleDropdown = By.XPath("//label[normalize-space()='User Role']/ancestor::div[contains(@class, 'oxd-input-group')]//div[contains(@class, 'oxd-select-text')]");
        private readonly By EmployeeName = By.XPath("//label[contains(text(), 'Employee Name')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By StatusDropdown = By.XPath("//label[normalize-space()='Status']/ancestor::div[contains(@class, 'oxd-input-group')]//div[contains(@class, 'oxd-select-text')]");
        private readonly By Username = By.XPath("//label[contains(text(), 'Username')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By Password = By.XPath("//label[(text()='Password')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By ConfirmPassword = By.XPath("//label[(text()='Confirm Password')] //ancestor::div[contains(@class, 'oxd-grid-item--gutters')] //descendant::input");
        private readonly By CancelButton = By.XPath("//div[@class='oxd-form-actions'] //button[@type='button']");
        private readonly By SaveButton = By.XPath("//div[@class='oxd-form-actions'] //button[@type='submit']");
        private readonly By FormSpinner = By.XPath("//div[@class='oxd-form-loader'] //div[@class='oxd-loading-spinner']");
        private readonly By TableSpinner = By.XPath("//div[@class='oxd-table-loader'] //div[@class='oxd-loading-spinner']");

        //Locators for delete user 
        private readonly By UserTable = By.XPath("//div[@class='oxd-table-body'] //div[@class='oxd-table-card']");
        private readonly By TrashCan = By.XPath(".//descendant::i[@class='oxd-icon bi-trash']");
        private readonly By Pencil = By.XPath(".//descendant::i[@class='oxd-icon bi-pencil-fill']");
        private readonly By DeleteHeader = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-modal-header']");
        private readonly By DeleteMessage = By.XPath("//div[@class='oxd-dialog-container-default--inner'] //div[@class='orangehrm-text-center-align']");
        private readonly By DeleteCancel = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' No, Cancel ')]");
        private readonly By DeleteConfirm = By.XPath("//div[@class='orangehrm-modal-footer'] //button[(text() = ' Yes, Delete ')]");
        //Locators for toast message
        internal readonly By ToastMessage = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-message')]");
        internal readonly By ToastHeader = By.XPath("//div[@class='oxd-toast-start'] //p[contains(@class, 'oxd-text--toast-title')]");
        internal readonly By NextButton = By.XPath("//nav[@aria-label='Pagination Navigation']//i[@class='oxd-icon bi-chevron-right']");

        public IWebElement NavigateToAdminTabs()
        {
            var element = DriverFactory.Driver.FindElement(MenuItem("User Management"));
            element.Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, Add);
            return element;
        }

        public By SearchUser(string username)
        {
            AllureApi.Step($"Search for user {username}");
            By expectedRow = By.XPath($"//div[@role='row'][.//div[@role='cell'][2][normalize-space()='{username}']]");

            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, UserTable);
            WaitHelper.WaitTableSpinnerToDisappear(DriverFactory.Driver);

            DriverFactory.Driver.FindElement(UserNameTextBox).SendKeys(username);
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

        public UserDetailsFromList GetUserDetailsFromList(By row)
        {
            var userDetails = new UserDetailsFromList
                (
                    UserName: DriverFactory.Driver.FindElement(row)
                    .FindElement(By.XPath(".//div[@role='cell'][2]")).Text,
                    UserRole: DriverFactory.Driver.FindElement(row).
                    FindElement(By.XPath(".//div[@role='cell'][3]")).Text,
                    EmpName: DriverFactory.Driver.FindElement(row).
                    FindElement(By.XPath(".//div[@role='cell'][4]")).Text,
                    Status: DriverFactory.Driver.FindElement(row).
                    FindElement(By.XPath(".//div[@role='cell'][5]")).Text
                );
            AllureApi.Step($"User Details: Username: {userDetails.UserName}, UserRole: {userDetails.UserRole}, " +
                $"EmpName: {userDetails.EmpName}, Status: {userDetails.Status}");
            return userDetails;
        }

        public List<string> AddNewUser(string userName)
        {
            WaitHelper.WaitAndClick(DriverFactory.Driver, Add);
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, AddUserForm);
            WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
            AllureApi.Step("Select Admin Role");
            //DriverFactory.Driver.FindElement(RoleDropdown).Click();
            //DriverFactory.Driver.FindElement(By.XPath("//div[@role='listbox']//span[normalize-space()='Admin']")).Click();
            SelectCustomDropdown(DriverFactory.Driver, RoleDropdown, ListBox("Admin"));
            AllureApi.Step("Select Enabled Status");
            //DriverFactory.Driver.FindElement(StatusDropdown).Click();
            //DriverFactory.Driver.FindElement(By.XPath("//div[@role='listbox']//span[normalize-space()='Enabled']")).Click();
            SelectCustomDropdown(DriverFactory.Driver, StatusDropdown, ListBox("Enabled"));
            AllureApi.Step("Enter Username and Password");
            DriverFactory.Driver.FindElement(Username).SendKeys(userName);
            DriverFactory.Driver.FindElement(Password).SendKeys("Test@987456");
            DriverFactory.Driver.FindElement(ConfirmPassword).SendKeys("Test@987456");
            AllureApi.Step("Select Employee Name");
            SelectAutoCompleteOption(EmployeeName, "a");
            var values = DriverFactory.Driver.FindElements(UserCreationValues);
            List<string> selectedValues = new List<string>();
            foreach (var value in values)
            {
                var autocomplete = value.FindElements(By.XPath(".//input"));
                if (autocomplete.Count > 0)
                    selectedValues.Add(autocomplete[0].GetAttribute("value"));
                else if (!string.IsNullOrWhiteSpace(value.Text))
                    selectedValues.Add(value.Text);
                else
                    selectedValues.Add(value.GetAttribute("value"));
            }
            AllureApi.Step("Click Save Button");
            DriverFactory.Driver.FindElement(SaveButton).Click();
            return selectedValues;
        }

        public string UpdateUser(string username)
        {
            var name = TestHelper.GetRandomString(8);
            var row = SearchUser(username);
            DriverFactory.Driver.FindElement(row).FindElement(Pencil).Click();
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, EditUserForm);
            WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
            int attempts = 0;
            int maxTries = 10;
            do
            {
                DriverFactory.Driver.FindElement(Username).Click();
                DriverFactory.Driver.FindElement(Username).SendKeys(Keys.Control + "a");
                DriverFactory.Driver.FindElement(Username).SendKeys(Keys.Backspace);
                attempts++;
            } while (DriverFactory.Driver.FindElement(Username).GetAttribute("value") != "" && attempts < maxTries);

            DriverFactory.Driver.FindElement(Username).SendKeys(name);
            DriverFactory.Driver.FindElement(SaveButton).Click();
            return name;
        }

        public void DeleteUserByName(string username)
        {
            var row = SearchUser(username);
            if (DriverFactory.Driver.FindElements(TrashCan).Count > 0)
            {
                DriverFactory.Driver.FindElement(row).FindElement(TrashCan).Click();
                DriverFactory.Driver.FindElement(DeleteConfirm).Click();
            }
        }

        public void DeleteUserByRow(By row)
        {
            if (DriverFactory.Driver.FindElements(TrashCan).Count > 0)
            {
                DriverFactory.Driver.FindElement(row).FindElement(TrashCan).Click();
                DriverFactory.Driver.FindElement(DeleteConfirm).Click();
            }
        }
        public void SelectAutoCompleteOption(By locator, string inputText)
        {
            var wait = new DefaultWait<IWebDriver>(DriverFactory.Driver)
            {
                Timeout = TimeSpan.FromSeconds(20),
                PollingInterval = TimeSpan.FromMilliseconds(300),
                Message = $"Timed out waiting for autocomplete suggestions for '{inputText}'"
            };
            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException)
            );

            By listBox = By.XPath("//div[@role='listbox']");
            By listBoxOption = By.XPath("//div[@role='listbox']//div[@role='option']");

            var input = DriverFactory.Driver.FindElement(locator);
            input.Click();
            input.SendKeys(inputText);

            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, listBox);

            wait.Until(driver =>
            {
                var selections = driver.FindElements(listBoxOption);
                if (selections.Count == 0)
                {
                    return false;
                }

                // Keep polling if "Searching...." is still shown at the top
                if (selections[0].Text.Contains("Searching", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                var validOption = selections.FirstOrDefault(opt =>
                    opt.Displayed &&
                    !string.IsNullOrWhiteSpace(opt.Text) &&
                    !opt.Text.Contains("Searching", StringComparison.OrdinalIgnoreCase) &&
                    !opt.Text.Contains("No Records Found", StringComparison.OrdinalIgnoreCase));

                if (validOption == null)
                {
                    return false;
                }

                validOption.Click();
                return true;
            });
        }


        public static void SelectCustomDropdown(IWebDriver driver, By dropdownTrigger, By optionLocator, int timeoutInSeconds = 15)
        {
            DefaultWait<IWebDriver> wait = new(driver)
            {
                Timeout = TimeSpan.FromSeconds(timeoutInSeconds),
                PollingInterval = TimeSpan.FromMilliseconds(400),
                Message = $"Timed out selecting option {optionLocator} from dropdown {dropdownTrigger}"
            };

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException)
            );

            By listBox = By.XPath("//div[@class='oxd-select-dropdown --positon-bottom']");
            By listBoxOptions = By.XPath("//div[@class='oxd-select-option']");

            wait.Until(d =>
            {
                // Wait if OrangeHRM's form loader overlay is covering the dropdown
                if (d.FindElements(By.CssSelector("div.oxd-form-loader")).Any(e => e.Displayed))
                    return false;

                // If the dropdown option isn't visible yet, click the dropdown trigger to open it
                var options = d.FindElements(optionLocator);
                if (!options.Any(o => o.Displayed))
                {
                    d.FindElement(dropdownTrigger).Click();
                    WaitHelper.WaitUntilElementVisible(d, listBox);
                    return false; // Wait for next 400ms poll so the listbox renders cleanly
                }

                // Option is visible—click it
                if (d.FindElements(listBoxOptions).Count > 1)
                {
                    options.First(o => o.Displayed).Click();
                    return true;
                }
                else
                {
                    throw new Exception($"Dropdown option {optionLocator} not found or not visible.");
                }
            });
        }


        public void PaginationCase(string name)
        {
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
                {
                    WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, ToastMessage);
                    break;
                }
                var nextPages = DriverFactory.Driver.FindElements(NextButton);

                if (!nextPages.Any())
                {
                    break;
                }
                nextPages[0].Click();
            }
        }
    }

    public record UserDetailsFromList(string UserName, string UserRole, String EmpName, String Status);

    public record UserCreationDetails(string UserName, string UserRole, String EmpName, String Status);
}
