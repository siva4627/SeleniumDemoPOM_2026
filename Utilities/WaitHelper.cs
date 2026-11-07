using NPOI.XSSF.UserModel.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public static class WaitHelper
    {
        public static void ExplicitWait(IWebDriver driver, int sec)
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(sec);
        }

        public static bool WaitFormSpinnerToDisappear(IWebDriver driver, By locator)
        {
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(10));
                return wait.Until(x =>
                {
                    try
                    {
                        return !x.FindElement(locator).Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return true; // Element is not present, so it's considered "disappeared"
                    }
                    catch (StaleElementReferenceException)
                    {
                        return true; // Element is stale, so it's considered "disappeared"
                    }
                });
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new WebDriverTimeoutException(
                    $"Element '{locator}' was not visible within 10 seconds.", ex);
            }
        }

        public static IWebElement WaitUntilElementVisible(IWebDriver driver, By locator)
        {
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(10));
                return wait.Until(x =>
                {
                    try
                    {
                        var element = x.FindElement(locator);
                        return element.Displayed ? element : null;
                    }
                    catch (NoSuchElementException)
                    {
                        return null;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return null;
                    }
                });
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new WebDriverTimeoutException(
                    $"Element '{locator}' was not visible within 10 seconds.", ex);
            }
        }
    }
}
