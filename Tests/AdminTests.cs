using Allure.Net.Commons;
using Allure.NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

[assembly: LevelOfParallelism(4)]
namespace Selenium_POM_2026.Tests
{
    [TestFixture]
    [AllureNUnit]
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
            ClassicAssert.AreEqual("OrangeHRM", loginPage.GetTitle());
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            adminPage.AddNewUser();
        }

        [Test]
        //[Ignore("not needed now")]
        public void DeleteUserTest()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            ClassicAssert.AreEqual("OrangeHRM", loginPage.GetTitle());
            homepage.NavigateTo(HomePage.Leftmenuitem.Admin);
            var name = adminPage.AddNewUser();
            adminPage.DeleteUser(name);
        }
    }
}
