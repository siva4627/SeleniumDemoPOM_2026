using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

//[assembly: LevelOfParallelism(4)]
namespace Selenium_POM_2026.Tests
{
    [TestFixture]
    [AllureNUnit]
    [AllureSuite("Admin Moduel")]
    [Category("Admin")]
    //[Parallelizable(ParallelScope.Children)]
    internal class AdminTests : BaseTest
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
        public async Task DeleteUserTest()
        {
            Console.WriteLine($"Thread Before API : {Environment.CurrentManagedThreadId}");
            Console.WriteLine($"Driver Before API : {DriverFactory.Driver == null}");
            AllureApi.Step("Creating new users by using api services");
            var apiService = new ApiHelperServices();
            var response = await apiService.CreateUserForUITest();
            //Console.WriteLine($"Driver Type: {DriverFactory.Driver?.GetType().Name}");
            //Console.WriteLine($"Thread After API : {Environment.CurrentManagedThreadId}");
            //Console.WriteLine($"Driver After API : {DriverFactory.Driver == null}");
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

        [Test]
        public async Task SearchUserTest()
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
            var userDetails = adminPage.SearchUser(response.Data.UserName);
            Assert.Multiple(() =>
            {
                Assert.That(userDetails.UserName, Is.EqualTo(response.Data.UserName));
                Assert.That(userDetails.UserRole, Is.EqualTo(response.Data.UserRole.DisplayName));
            });
            //Delete using an Api services
            await apiService.DeleteUser(response.Data.Id);
        }

        [Test]
        public async Task UpdateUserTest()
        {
            var apiService = new ApiHelperServices();
            var response = await apiService.CreateUserForUITest();
            Console.WriteLine(response.Data.UserName);
            Console.WriteLine(response.Data.Id);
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
    }
}
