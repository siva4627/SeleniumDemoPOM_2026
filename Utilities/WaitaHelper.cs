using NPOI.XSSF.UserModel.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public static class WaitaHelper
    {
        // Wait for certain timeout - less preferred 
        public static void ExplicitWait(IWebDriver driver, int sec)
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(sec);
        }
 
        public static IWebElement WaitUntilElementVisible(IWebDriver driver, By locator)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            return wait.Until(X =>
            {
              var element =  X.FindElement(locator);
              return element.Displayed ? element : null;  
            });
        }
    }
}
