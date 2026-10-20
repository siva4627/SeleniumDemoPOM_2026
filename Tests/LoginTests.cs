using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using Selenium_POM_2026.Base;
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
    internal class LoginTests : BaseTest
    {
        private IWebDriver _driver;

        [Test]
        [AllureDescription("valid login function")]
        [AllureOwner("siva mohan")]
        [AllureSeverity(SeverityLevel.critical)]
        
        public void VerifyLogin()
        {
            LoginPage loginPage = new LoginPage(_driver);
            AllureApi.Step("Enter valid user name and password and click submit button");
            loginPage.Login();
            AllureApi.Step("Successful Valid Assertions");
            ClassicAssert.AreEqual("OrangeHRM", loginPage.GetTitle());

        }
    }
}
