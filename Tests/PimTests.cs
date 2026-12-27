using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Tests
{
    [TestFixture]
    [AllureNUnit]
    //[TestFixture("chrome")]
    //[TestFixture("edge")]
    [TestFixture("firefox")]
    [AllureSuite("Pim Moduel")]
    [Category("Pim")]
    public class PimTests : BaseTest
    {
        public PimTests() : base()
        {
        }
        public PimTests(string browser) : base(browser)
        {
        }
        public void VerifyPagination()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            AllureApi.Step("Verify Pagination");
            pimPage.CopilotDelete("0560");
        }

        [Test]
        public void VerifyAddEmployee()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);

            AllureApi.Step("Login using valid credentials");
            loginPage.Login();
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            AllureApi.Step("Add new employee");
            var empname = pimPage.AddEmployee();
            AllureApi.Step("Verify toast message");
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });
            AllureApi.Step("cleanup: deleting the employee..");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            var row = pimPage.SearchEmployeenew(empname);
            pimPage.DeleteEmployeeByRow(row);
        }

        [Test]
        public async Task VerifySearchEmployee()
        {
            AllureApi.Step("create new employee using API");
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);

            AllureApi.Step("login using valid credentials");
            loginPage.Login();
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            AllureApi.Step("Verify search..");
            var row = pimPage.SearchEmployeenew(empDetatils.Data.FirstName + " " + empDetatils.Data.MiddleName + " " + empDetatils.Data.LastName);
            Assert.That(row, Is.Not.Null, "Employee not found in the table");
            AllureApi.Step("cleanup: deleting the employee..");
            await apiServices.DeleteEmployee(empDetatils.Data.EmpNumber);
        }

        [Test]
        public async Task VerifyUpdateEmployee()
        {
            AllureApi.Step("create new employee using API");
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);

            AllureApi.Step("Login using valid credentials");
            loginPage.Login();
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            AllureApi.Step("Update employee details");
            pimPage.UpdateEmployeeNew(empDetatils.Data.FirstName + " " + empDetatils.Data.MiddleName + " " + empDetatils.Data.LastName);
            AllureApi.Step("Verify toast message");
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Updated"));
            });
            AllureApi.Step("cleanup: deleting the employee..");
            await apiServices.DeleteEmployee(empDetatils.Data.EmpNumber);
        }

        [Test]
        public async Task VerifyDeleteEmployee()
        {
            AllureApi.Step("create new employee using API");
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);

            AllureApi.Step("login using valid credentials");
            loginPage.Login();
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            var row = pimPage.SearchEmployeenew(empDetatils.Data.FirstName + " " + empDetatils.Data.MiddleName + " " + empDetatils.Data.LastName);
            AllureApi.Step("Delete employee...");
            pimPage.DeleteEmployeeByRow(row);
            AllureApi.Step("Verify toast message");
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
        }
    }
}
