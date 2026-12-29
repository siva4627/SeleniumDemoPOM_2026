using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

[assembly: Parallelizable(ParallelScope.All)]
[assembly: LevelOfParallelism(3)]
namespace Selenium_POM_2026.Tests.AdminTests
{
    //[TestFixture("chrome")]
    //[TestFixture("edge")]
    [TestFixture("firefox")]
    [AllureNUnit]
    [AllureSuite("Admin Module")]
    [Category("Admin")]
    internal class AdminTests : BaseTest
    {
        public AdminTests(string browser) : base(browser)
        {
        }

        public AdminTests() : base()
        {
        }

        [Test]
        public void AddNewUserTest()
        {
            LoginPage loginPage = new(DriverFactory.Driver);
            HomePage homepage = new(DriverFactory.Driver);
            AdminPage adminPage = new(DriverFactory.Driver);

            AllureApi.Step("Login user");
            loginPage.Login();
            AllureApi.Step("Create New User");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var name = TestHelper.GetRandomString(8);
            var userCreationValues = adminPage.AddNewUser(name);

            AllureApi.Step("Verify toast messages");
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });

            AllureApi.Step("Search through the users list");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var row = adminPage.SearchUser(name);
            var userDetails = adminPage.GetUserDetailsFromList(row);
            var expectedValues = new List<string>
            {
                userDetails.UserName,
                userDetails.UserRole,
                userDetails.Status
            };

            AllureApi.Step("Assert user creation values");
            Assert.That(userCreationValues, Is.SupersetOf(expectedValues));
            AllureApi.Step("Delete the user created");
            adminPage.DeleteUserByRow(row);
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

            AllureApi.Step("Login using valid credentials");
            loginPage.Login();
            AllureApi.Step("Deleting the newly created user");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            adminPage.DeleteUserByName(response.Data.UserName);

            AllureApi.Step("Assert toast messages");
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
            AllureApi.Step("Verify user actually deleted from the list");
            var check = await apiService.GetSpecificUser(response.Data.Id);
            Assert.That(check.Data, Is.Null);
        }

        [Test]
        public async Task SearchUserTest()
        {
            AllureApi.Step("Creating new users by using api services");
            var apiService = new ApiHelperServices();
            var response = await apiService.CreateUserForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);

            AllureApi.Step("Login using valid credentials");
            loginPage.Login();
            AllureApi.Step("Search newly created user");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var row = adminPage.SearchUser(response.Data.UserName);
            var userDetails = adminPage.GetUserDetailsFromList(row);
            var expectedValues = new List<string>
            {
                userDetails.UserName,
                userDetails.UserRole,
                userDetails.Status
            };

            AllureApi.Step("Assert toast message");
            Assert.Multiple(() =>
            {
                Assert.That(userDetails.UserName, Is.EqualTo(response.Data.UserName));
                Assert.That(userDetails.UserRole, Is.EqualTo(response.Data.UserRole.DisplayName));
            });
            AllureApi.Step("Clean up: Delete the user");
            await apiService.DeleteUser(response.Data.Id);
        }

        [Test]
        public async Task UpdateUserTest()
        {
            AllureApi.Step("Creating new users by using api services");
            var apiService = new ApiHelperServices();
            var response = await apiService.CreateUserForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);

            AllureApi.Step("Login using valid credentials");
            loginPage.Login();
            AllureApi.Step("Update user data (username)");
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var updatedName = adminPage.UpdateUser(response.Data.UserName);
            AllureApi.Step("Assert toast messages");
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Updated"));
                Assert.That(updatedName, Is.Not.EqualTo(response.Data.UserName));
            });
            AllureApi.Step("Clean up: Delete the user");
            await apiService.DeleteUser(response.Data.Id);
        }
    }
}
