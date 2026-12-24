using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Models;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Tests.Automation_Suites.SmokeTests
{
    [TestFixture("chrome")]
    [TestFixture("edge")]
    [TestFixture("firefox")]
    [AllureNUnit]
    [AllureSuite("Smoke Tests UI")]
    internal class SmokeTests_UI(string browser) : BaseTest(browser)
    {
        [Test]
        public void AddNewUserTest()
        {
            LoginPage loginPage = new(DriverFactory.Driver);
            HomePage homepage = new(DriverFactory.Driver);
            AdminPage adminPage = new(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(TestHelper.GetTitle(DriverFactory.Driver), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Create New User");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var name = Guid.NewGuid().ToString("N")[..8];
            var userCreationValues = adminPage.AddNewUser(name);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });
            AllureApi.Step("Search through the users list");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var userDetails = adminPage.SearchUser(name);
            var expectedValues = new List<string>
            {
                userDetails.UserName,
                userDetails.UserRole,
                userDetails.Status
            };
            Assert.That(userCreationValues, Is.SupersetOf(expectedValues));
            AllureApi.Step("Delete the user created");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            adminPage.DeleteUser(name);
        }

        [Test]
        public async Task UpdateUserTest()
        {
            var apiService = new ApiHelperServices();
            var response = await apiService.CreateUserForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var updatedName = adminPage.UpdateUser(response.Data.UserName);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Updated"));
            });
            //Delete using an Api services
            await apiService.DeleteUser(response.Data.Id);
        }

        [Test]
        public async Task DeleteUserTest()
        {
            AllureApi.Step("Creating new users by using api services");
            var apiService = new ApiHelperServices();
            var response = await apiService.CreateUserForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Deleting the newly created user");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            adminPage.DeleteUser(response.Data.UserName);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
            AllureApi.Step("Verify user actually deleted from the list");
            var check = await apiService.GetSpecificUser(response.Data.Id);
            Assert.That(check.Data, Is.Null);
        }

        [TestCaseSource(typeof(DataProvider), nameof(DataProvider.LoginData))]      //object creation
        [TestCaseSource(typeof(DataProvider), nameof(DataProvider.GetLoginData))]   // creation of method which yeild return
        [TestCaseSource(typeof(DataProvider), nameof(DataProvider.TestLoginData))]  // using testcase attribute as a type 
        public void VerifyLoginUsingTestSource(string name, string pwd)
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homePage = new HomePage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login(name, pwd);
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            homePage.LogOut();
        }

        [Test]
        public void VerifyAddEmployee()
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
            //WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, pimPage.UserTable);
            var empname = pimPage.AddEmployee();
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });
            //ceanup
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.DeleteEmployee(empname);
        }

        [Test]
        public async Task VerifyUpdateEmployee()
        {
            //Add employee using api 
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.UpdateEmployee(empDetatils.Data.FirstName);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Updated"));
            });
            //celanup
            await apiServices.DeleteEmployee(empDetatils.Data.EmpNumber);
        }

        [Test]
        public async Task VerifyDeleteEmployee()
        {
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            //homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            //var name = pimPage.AddEmployee();
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.DeleteEmployee(empDetatils.Data.FirstName);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
        }
    }
}

