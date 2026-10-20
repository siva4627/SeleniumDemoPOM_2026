using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Base
{
    public class BaseTest
    {
        [SetUp]
        public void Setup()
        {
            DriverFactory.InitializeDriver(ConfigReader.Browser);
            DriverFactory.Driver.Navigate().GoToUrl(ConfigReader.BaseUrl);
            DriverFactory.Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(45);
        }

        [TearDown]
        public void TearDown()
        { 
            DriverFactory.QuitDriver();
        }  
    }
}
