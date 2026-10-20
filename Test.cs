using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026
{
    internal class Test
    {
        [Test]
        public void Options()
        {
            //chrome options 
            ChromeOptions options = new ChromeOptions();  //Instantiate the specific browser options class
            options.AddArgument("--start-maximized");
            //options.AddArgument("--headless=new");  // Runs modern headless mode
            //Set standard global capabilities via properties
            options.AcceptInsecureCertificates = true;
            //options.AddExcludedArgument("disable-popup-blocking");
            options.PageLoadStrategy = PageLoadStrategy.Normal;
            //Set special capabilities like UnexpectedAlertBehavior
            options.UnhandledPromptBehavior = UnhandledPromptBehavior.Accept;

            IWebDriver driver = new ChromeDriver(options);
            driver.Navigate().GoToUrl("https://parabank.parasoft.com/");
            ClassicAssert.AreEqual(driver.Title, "ParaBank | Welcome | Online Banking");
            driver.Quit();

        }
    }
}
