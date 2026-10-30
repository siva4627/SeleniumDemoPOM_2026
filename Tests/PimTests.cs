using Allure.Net.Commons;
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
        //[Ignore("not needed now")]
        public void VerifyPagination()
        {
            LoginPage loginPage = new LoginPage(DriverFactory.Driver);
            HomePage homepage = new HomePage(DriverFactory.Driver);
            PimPage pimPage = new PimPage(DriverFactory.Driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            Assert.That(loginPage.GetTitle(), Is.EqualTo("OrangeHRM"));
            ClassicAssert.AreEqual("OrangeHRM", loginPage.GetTitle());
            homepage.NavigateTo(HomePage.Leftmenuitem.PIM);
            pimPage.CopilotDelete("0249");
        }
    }
}
