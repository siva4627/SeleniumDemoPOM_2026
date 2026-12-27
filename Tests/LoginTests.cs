using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Models;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Tests.LoginTests
{
    [TestFixture]
    [AllureNUnit]
    //[TestFixture("chrome")]
    //[TestFixture("edge")]
    //[TestFixture("firefox")]
    [Category("Login")]
    [AllureSuite("Login Module")]
    [Author("Siva Mohan")]
    internal class LoginTests : BaseTest
    {
        public LoginTests() : base()
        {
        }
        public LoginTests(string browser) : base(browser)
        {
        }

        [Test]
        [Description("Verify valid login")]
        [Author("Siva")]
        [Category("Smoke")]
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

        private static string TestDataPath(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
    }
}
