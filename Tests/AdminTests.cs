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
    [Category("sanity")]
    //[Parallelizable(ParallelScope.Children)]
    internal class AdminTests : BaseTest
    {
        [Test]
        public void AddNewUserTest()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(TestHelper.GetTitle(DriverFactory.Driver), Is.EqualTo("OrangeHRM"));
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var name = adminPage.AddNewUser();
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });

            //clean up
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            adminPage.DeleteUser(name);
        }

        [Test]
        public async Task DeleteUserTest()
        {
            //Creating an user using Api services ? 
            Console.WriteLine($"Thread Before API : {Environment.CurrentManagedThreadId}");
            Console.WriteLine($"Driver Before API : {DriverFactory.Driver == null}");
            var apiService = new ApiHelperServices();
            var response = await apiService.CreateUserForUITest();
            Console.WriteLine(response.Data.UserName);
            Console.WriteLine($"Driver Type: {DriverFactory.Driver?.GetType().Name}");
            //Console.WriteLine($"Thread After API : {Environment.CurrentManagedThreadId}");
            //Console.WriteLine($"Driver After API : {DriverFactory.Driver == null}");


            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            adminPage.DeleteUser(response.Data.UserName);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
        }

        [Test]
        public async Task SearchUserTest()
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
            var userDetails = adminPage.SearchUser(response.Data.UserName);
            Assert.Multiple(() =>
            {
                Assert.That(userDetails.UserName, Is.EqualTo(response.Data.UserName));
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
