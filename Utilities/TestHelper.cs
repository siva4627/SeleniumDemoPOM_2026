using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public class TestHelper
    {
        public static string GetTitle(IWebDriver driver)
        {
            return driver.Title.ToString();
        }

        public static string GetURL(IWebDriver driver)
        {
            return driver.Url.ToString();
        }

        public static string GetToast(IWebDriver driver, By locator)
        {
            return driver.FindElement(locator).Text.ToString();
        }   
    }
}
