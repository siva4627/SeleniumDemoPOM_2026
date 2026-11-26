using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Models;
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
    [Category("smoke")]
    internal class LoginTests : BaseTest
    {
        [Test]
        [Description("Verify valid login")]
        [Author("Siva")]
        //[Category("Smoke")]
        //[Order(1)]     //Controls execution order and depricated 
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

        [Test]
        [Description("Verify valid login via DD")]
        [Author("Siva")]
        public void VerifyLoginUsingExcelReader()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            //ExcelReader excel = new ExcelReader(@"TestData\LoginData.xlsx", "sheet1");
            ExcelReader excel = new ExcelReader(TestDataPath("LoginData.xlsx"), "sheet1");
            string name = excel.GetCellData(1, 0);
            string pwd = excel.GetCellData(1, 1);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login(name, pwd);
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
        }

        [Test]
        [Description("Verify valid login via DD")]
        [Author("Siva")]
        public void VerifyLoginUsingExcelHeaderReader()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            //ExcelReader excel = new ExcelReader(@"TestData\LoginData.xlsx", "sheet1");
            ExcelReader excel = new ExcelReader(TestDataPath("LoginData.xlsx"), "sheet1");
            string name = excel.GetHeaderBasedCellData(1, "UserName");
            string pwd = excel.GetHeaderBasedCellData(1, "Password");
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login(name, pwd);
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
        }

        [Test]
        public void VerifyLoginUsingJsonReader()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homePage = new HomePage(DriverFactory.Driver);
            //var data = JsonReader.ReadLoginData(@"TestData\LoginData.json");
            //loginPage.Login(data.Username, data.Password);
            //homePage.LogOut();
            //var testData = JsonReader.ReadLoginTestData(@"TestData\LoginTestData.json");
            //loginPage.Login(testData.ValidLogin.Username, testData.ValidLogin.Password);
            //var listData = JsonReader.ReadLoginListData(@"TestData\LoginDataList.json");
            var listData = JsonReader.ReadLoginListData(TestDataPath("LoginDataList.json"));
            foreach (var item in listData)
            {
                loginPage.Login(item.Username, item.Password);
                homePage.LogOut();
            }
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
        }

        [TestCase("Admin", "admin123", Author = "siva", TestName = "Parameter Test", Category = "smoke", ExpectedResult = "OrangeHRM")]
        public string LoginusingParameter(string name, string pwd)
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login(name, pwd);
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            return loginPage.GetTitle();
        }

        //[TestCaseSource(typeof(DataProvider), nameof(DataProvider.LoginData))]      //object creation
        //[TestCaseSource(typeof(DataProvider), nameof(DataProvider.GetLoginData))]   // creation of method which yeild return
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

        private static string TestDataPath(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
    }
}
