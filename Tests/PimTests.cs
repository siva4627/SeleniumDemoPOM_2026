using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Selenium_POM_2026.Base;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Tests
{
    [TestFixture]
    [AllureNUnit]
    [Parallelizable(ParallelScope.All)]
    public class PimTests : BaseTest
    {
        [Test]
        [AllureSuite("PIM Modue")]
        [AllureSubSuite("Pagination")]
        [AllureOwner("siva")]
        [AllureSeverityAttribute(SeverityLevel.normal)]
        [AllureTag("smoke")]
        [AllureFeature("Delete Employee")]
        [AllureStory("Find the employee through list and delete it")]
        [AllureDescription("Verify that user can navigate between pages using pagination controls.")]
        [AllureLink("JIRA-125")]
        [AllureIssue("BUG-201")]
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
            pimPage.CopilotDelete("0367");
        }
    }
}
