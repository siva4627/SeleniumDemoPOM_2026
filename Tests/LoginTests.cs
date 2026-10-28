using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Tests
{
    [TestFixture]
    [AllureNUnit]
    [Category("sanity")]
    internal class LoginTests : BaseTest
    {
        [Test]
        [AllureDescription("valid login function")]
        [AllureOwner("siva mohan")]
        [AllureSeverity(SeverityLevel.critical)]
        public void VerifyLogin()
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
            //adminPage.CollapseSidePanel();
            //adminPage.ExpandSidePanel();
            var name = adminPage.AddNewUser();
            adminPage.DeleteUser(name);
        }

        [Test]
        [Category("smoke")]
        public void VerifyLoginUsingExcelReader()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            ExcelReader excel = new ExcelReader(@"TestData\LoginData.xlsx", "sheet1");
            string name = excel.GetCellData(1, 0);
            string pwd = excel.GetCellData(1, 1);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login(name, pwd);
            AllureApi.Step("Successful Valid Assertions");
            ClassicAssert.AreEqual("OrangeHRM", loginPage.GetTitle());
        }
    }
}
