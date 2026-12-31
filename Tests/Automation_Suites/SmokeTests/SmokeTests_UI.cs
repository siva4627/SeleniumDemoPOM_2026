using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Tests.Automation_Suites.SmokeTests
{
    [TestFixture("chrome")]
    [TestFixture("edge")]
    [TestFixture("firefox")]
    [AllureNUnit]
    [AllureSuite("Smoke Tests UI")]
    internal class SmokeTests_UI : BaseTest
    {
        public SmokeTests_UI()
        {

        }

        public SmokeTests_UI(string browser) : base(browser)
        {
        }

        //[Test]
        //public void AddNewUserTest()
        //{
        //    LoginPage loginPage = new(DriverFactory.Driver);
        //    HomePage homepage = new(DriverFactory.Driver);
        //    AdminPage adminPage = new(DriverFactory.Driver);

        //    AllureApi.Step("Login user");
        //    loginPage.Login();
        //    AllureApi.Step("Create New User");
        //    homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
        //    var name = TestHelper.GetRandomString(8);
        //    var userCreationValues = adminPage.AddNewUser(name);

        //    AllureApi.Step("Verify toast messages");
        //    Assert.Multiple(() =>
        //    {
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Saved"));
        //    });

        //    AllureApi.Step("Search through the users list");
        //    homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
        //    var row = adminPage.SearchUser(name);
        //    var userDetails = adminPage.GetUserDetailsFromList(row);
        //    var expectedValues = new List<string>
        //    {
        //        userDetails.UserName,
        //        userDetails.UserRole,
        //        userDetails.Status
        //    };

        //    AllureApi.Step("Assert user creation values");
        //    Assert.That(userCreationValues, Is.SupersetOf(expectedValues));
        //    AllureApi.Step("Delete the user created");
        //    adminPage.DeleteUserByRow(row);
        //}

        //[Test]
        //public async Task DeleteUserTest()
        //{
        //    AllureApi.Step("Creating new users by using api services");
        //    var apiService = new ApiHelperServices();
        //    var response = await apiService.CreateUserForUITest();
        //    LoginPage loginPage = new LoginPage(DriverFactory.Driver);
        //    HomePage homepage = new HomePage(DriverFactory.Driver);
        //    AdminPage adminPage = new AdminPage(DriverFactory.Driver);

        //    AllureApi.Step("Login using valid credentials");
        //    loginPage.Login();
        //    AllureApi.Step("Deleting the newly created user");
        //    homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
        //    adminPage.DeleteUserByName(response.Data.UserName);

        //    AllureApi.Step("Assert toast messages");
        //    Assert.Multiple(() =>
        //    {
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
        //    });
        //    AllureApi.Step("Verify user actually deleted from the list");
        //    var check = await apiService.GetSpecificUser(response.Data.Id);
        //    Assert.That(check.Data, Is.Null);
        //}

        //[Test]
        //public async Task UpdateUserTest()
        //{
        //    AllureApi.Step("Creating new users by using api services");
        //    var apiService = new ApiHelperServices();
        //    var response = await apiService.CreateUserForUITest();
        //    LoginPage loginPage = new LoginPage(DriverFactory.Driver);
        //    HomePage homepage = new HomePage(DriverFactory.Driver);
        //    AdminPage adminPage = new AdminPage(DriverFactory.Driver);

        //    AllureApi.Step("Login using valid credentials");
        //    loginPage.Login();
        //    AllureApi.Step("Update user data (username)");
        //    homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
        //    var updatedName = adminPage.UpdateUser(response.Data.UserName);
        //    AllureApi.Step("Assert toast messages");
        //    Assert.Multiple(() =>
        //    {
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Updated"));
        //        Assert.That(updatedName, Is.Not.EqualTo(response.Data.UserName));
        //    });
        //    AllureApi.Step("Clean up: Delete the user");
        //    await apiService.DeleteUser(response.Data.Id);
        //}

        //[TestCaseSource(typeof(DataProvider), nameof(DataProvider.LoginData))]
        //[TestCaseSource(typeof(DataProvider), nameof(DataProvider.GetLoginData))]
        //[TestCaseSource(typeof(DataProvider), nameof(DataProvider.TestLoginData))]
        //public void VerifyLoginUsingTestSource(string name, string pwd)
        //{
        //    LoginPage loginPage = new LoginPage(DriverFactory.Driver);
        //    HomePage homePage = new HomePage(DriverFactory.Driver);
        //    AllureApi.Step("Enter valid user name and password and click submit button");
        //    loginPage.Login(name, pwd);
        //    AllureApi.Step("Successful Valid Assertions");
        //    Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
        //    homePage.LogOut();
        //}

        //[Test]
        //public void VerifyAddEmployee()
        //{
        //    LoginPage loginPage = new LoginPage(DriverFactory.Driver);
        //    HomePage homepage = new HomePage(DriverFactory.Driver);
        //    PimPage pimPage = new PimPage(DriverFactory.Driver);

        //    AllureApi.Step("Login using valid credentials");
        //    loginPage.Login();
        //    AllureApi.Step("Navigate to PIM");
        //    homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
        //    AllureApi.Step("Add new employee");
        //    var empname = pimPage.AddEmployee();
        //    AllureApi.Step("Verify toast message");
        //    Assert.Multiple(() =>
        //    {
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Saved"));
        //    });
        //    WaitHelper.WaitFormSpinnerToDisappear(DriverFactory.Driver);
        //    AllureApi.Step("cleanup: deleting the employee..");
        //    homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
        //    var row = pimPage.SearchEmployeenew(empname);
        //    pimPage.DeleteEmployeeByRow(row);
        //}

        //[Test]
        //public async Task VerifyUpdateEmployee()
        //{
        //    AllureApi.Step("create new employee using API");
        //    var apiServices = new ApiHelperServices();
        //    var empDetatils = await apiServices.CreateEmployeeForUITest();
        //    LoginPage loginPage = new LoginPage(DriverFactory.Driver);
        //    HomePage homepage = new HomePage(DriverFactory.Driver);
        //    PimPage pimPage = new PimPage(DriverFactory.Driver);

        //    AllureApi.Step("Login using valid credentials");
        //    loginPage.Login();
        //    AllureApi.Step("Navigate to PIM");
        //    homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
        //    AllureApi.Step("Update employee details");
        //    pimPage.UpdateEmployeeNew(empDetatils.Data.FirstName + " " + empDetatils.Data.MiddleName);
        //    AllureApi.Step("Verify toast message");
        //    Assert.Multiple(() =>
        //    {
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
        //        Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Updated"));
        //    });
        //    AllureApi.Step("cleanup: deleting the employee..");
        //    await apiServices.DeleteEmployee(empDetatils.Data.EmpNumber);
        //}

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
            var row = pimPage.SearchEmployeenew(empDetatils.Data.FirstName + " " + empDetatils.Data.MiddleName);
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

