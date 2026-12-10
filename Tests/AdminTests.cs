using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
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
    // [Parallelizable(ParallelScope.All)]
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
            adminPage.AddNewUser();
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });

            //Delete the user using api
        }

        [Test]
        public void DeleteUserTest()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var name = adminPage.AddNewUser();
            Console.WriteLine(name);
            adminPage.DeleteUser(name);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
        }

        [Test]
        public void SearchUserTest()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var name = adminPage.AddNewUser();
            var userDetails = adminPage.SearchUser(name);
            Assert.Multiple(() =>
            {
                Assert.That(userDetails.UserName, Is.EqualTo(name));
            });
        }

        [Test]
        public void UpdateUserTest()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var name = adminPage.AddNewUser();
            var updatedName = adminPage.UpdateUser(name);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, adminPage.ToastMessage), Is.EqualTo("Successfully Updated"));
            });
        }
    }
}
