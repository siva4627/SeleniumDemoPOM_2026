using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Selenium_POM_2026.Utilities
{
    public static class WaitHelper
    {
        public static void ExplicitWait(IWebDriver driver, int sec)
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(sec);
        }

        public static bool WaitFormSpinnerToDisappear(IWebDriver driver)
        {
            By formSpinner = By.XPath("//div[@class='oxd-form-loader'] //div[@class='oxd-loading-spinner']");
            WaitUntilElementVisible(driver, formSpinner);
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(10));
                return wait.Until(x =>
                {
                    try
                    {

                        return !x.FindElement(formSpinner).Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return true; // Element is not present, so it's considered "disappeared"
                    }
                    catch (StaleElementReferenceException)
                    {
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new WebDriverTimeoutException(
                    $"Element was not visible within 20 seconds.", ex);
            }
        }

        public static bool WaitTableSpinnerToDisappear(IWebDriver driver)
        {
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(10));
                By formSpinner = By.XPath("//div[@class='oxd-table-loader'] //div[@class='oxd-loading-spinner']");
                return wait.Until(x =>
                {
                    try
                    {
                        //WaitUntilElementVisible(x, formSpinner);
                        return !x.FindElement(formSpinner).Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return true; // Element is not present, so it's considered "disappeared"
                    }
                    catch (StaleElementReferenceException)
                    {
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new WebDriverTimeoutException(
                    $"Element was not visible within 20 seconds.", ex);
            }
        }

        public static IWebElement WaitUntilElementVisible(IWebDriver driver, By locator)
        {
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(20));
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
                    $"Element '{locator}' was not visible within 20 seconds.", ex);
            }
        }

        public static void WaitAndClick(IWebDriver driver, By locator)
        {
            DefaultWait<IWebDriver> fluentwait = new DefaultWait<IWebDriver>(driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromSeconds(10),
                Message = $"waiting for the locator{locator}"
            };
            try
            {
                bool result = fluentwait.Until(d => d.FindElement(locator).Displayed);
                if (result)
                {
                    driver.FindElement(locator).Click();
                }
            }
            catch
            {
                fluentwait.IgnoreExceptionTypes(typeof(NoSuchElementException));
            }
        }
    }
}
