using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Tests
{
    [TestFixture]
    [AllureNUnit]
    //[Parallelizable(ParallelScope.All)]
    public class PimTests : BaseTest
    {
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
            pimPage.CopilotDelete("0360");
        }

        [Test]
        public void VerifyAddingNewEmployee()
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
            pimPage.AddEmployee();
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Saved"));
            });
        }

        [Test]
        public void VerifySearchEmployee()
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
            var name = pimPage.AddEmployee();
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.SearchEmployee(name);
        }

        [Test]
        public void VerifyUpdateEmployee()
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
            var name = pimPage.AddEmployee();
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.UpdateEmployee(name);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Updated"));
            });
        }

        [Test]
        public void VerifyDeleteEmployee()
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
            var name = pimPage.AddEmployee();
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.DeleteEmployee(name);
            Assert.Multiple(() =>
            {
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastHeader), Is.EqualTo("Success"));
                Assert.That(TestHelper.GetToast(DriverFactory.Driver, pimPage.ToastMessage), Is.EqualTo("Successfully Deleted"));
            });
        }
    }
}
