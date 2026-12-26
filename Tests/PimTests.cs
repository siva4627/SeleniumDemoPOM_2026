using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Tests
{
    [TestFixture]
    [AllureNUnit]
    [TestFixture("chrome")]
    [TestFixture("edge")]
    [TestFixture("firefox")]
    [AllureSuite("Pim Moduel")]
    [Category("Pim")]
    public class PimTests : BaseTest
    {
        public PimTests() : base()
        {
        }
        public PimTests(string browser) : base(browser)
        {
        }


        [AllureSuite("PIM Moduel")]
        [AllureSubSuite("Pagination")]
        [AllureOwner("siva")]
        [AllureSeverityAttribute(SeverityLevel.normal)]
        [AllureTag("smoke")]
        [AllureFeature("Delete Employee")]
        [AllureStory("Find the employee through list and delete it")]
        [AllureDescription("Verify that user can navigate between pages using pagination controls.")]
        [AllureLink("JIRA-125")]
        [AllureIssue("BUG-201")]
        [Category("sanity")]
        public void VerifyPagination()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            AllureApi.Step("Verify Pagination");
            pimPage.CopilotDelete("0560");
        }

        [Test]
        public void VerifyAddEmployee()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            var empname = pimPage.AddEmployee();
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });
            //ceanup
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.DeleteEmployee(empname);
        }

        [Test]
        public async Task VerifySearchEmployee()
        {
            //Add employee using api 
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.SearchEmployee(empDetatils.Data.FirstName);
            //cleanup
            await apiServices.DeleteEmployee(empDetatils.Data.EmpNumber);
        }

        [Test]
        public async Task VerifyUpdateEmployee()
        {
            //Add employee using api 
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.UpdateEmployee(empDetatils.Data.FirstName);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Updated"));
            });
            //celanup
            await apiServices.DeleteEmployee(empDetatils.Data.EmpNumber);
        }

        [Test]
        public async Task VerifyDeleteEmployee()
        {
            var apiServices = new ApiHelperServices();
            var empDetatils = await apiServices.CreateEmployeeForUITest();
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            AllureApi.Step("Navigate to PIM");
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.DeleteEmployee(empDetatils.Data.FirstName);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
        }
    }
}
