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
    [Parallelizable(ParallelScope.All)]
    //[TestFixture("Chrome")]  //parameterized test fixture 
    //[TestFixture("Edge")]
    [AllureNUnit]
    [Author("Siva Mohan")]
    [Category("sanity")]
    internal class LoginTests : BaseTest
    {
        [Test]
        [Description("Verify valid login")]
        [Author("Siva")]
        [Category("Smoke")]
        [Order(1)]     //Controls execution order and depricated 
        //[Ignore("Reason")] //Skips test execution.
        public void VerifyLogin()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            AdminPage adminPage = new AdminPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            TestContext.WriteLine("Enter valid user name and password and click submit button");
            loginPage.Login();
            TestContext.WriteLine("Successful Valid Assertions");
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            
        }

        [TestCase("Admin", "admin123", Author = "siva", TestName = "Parameter Test", Category = "smoke", ExpectedResult = "OrangeHRM")]
        [Order(3)]
        //[Ignore("not needed now")]
        public string VerifyLoginUsingParameterized(string name, string pwd)
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login(name, pwd);
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            return loginPage.GetTitle();
        }

        [Test]
        [Description("Verify valid login via DD")]
        [Author("Siva")]
        [Retry(2)]
        [Order(2)]
        //[Ignore("Not really needed now")] 
        public void VerifyLoginUsingExcelReader()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            ExcelReader excel = new ExcelReader(@"TestData\LoginData.xlsx", "sheet1");
            string name = excel.GetCellData(1, 0);
            string pwd = excel.GetCellData(1, 1);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login(name, pwd);
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
        }
    }
}
