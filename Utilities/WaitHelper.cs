using NUnit.Framework;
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

        public static bool WaitFormSpinnerToDisappear(IWebDriver driver, int timeoutInSeconds = 20)
        {
            By formSpinner = By.XPath("//div[@class='oxd-form-loader'] //div[@class='oxd-loading-spinner']");
            if (IsDisplayed(driver, formSpinner))
            {
                try
                {
                    WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                    return wait.Until(x =>
                    {
                        try
                        {
                            return !x.FindElements(formSpinner).Any(e => e.Displayed);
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
                    //throw new WebDriverTimeoutException(
                    //    $"Element was not visible within 20 seconds.", ex);
                    TestContext.WriteLine($"Element was not visible within {timeoutInSeconds} seconds. Exception: {ex.Message}");
                }
            }
            return true;
        }

        public static bool WaitTableSpinnerToDisappear(IWebDriver driver, int timeoutInSeconds = 20)
        {
            By formSpinner = By.XPath("//div[@class='oxd-table-loader'] //div[@class='oxd-loading-spinner']");
            if (IsDisplayed(driver, formSpinner))
            {
                try
                {
                    WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeoutInSeconds));

                    return wait.Until(x =>
                    {
                        try
                        {
                            return !x.FindElements(formSpinner).Any(e => e.Displayed);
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
                    //throw new WebDriverTimeoutException(
                    //    $"Element was not visible within 20 seconds.", ex);
                    TestContext.WriteLine($"Element was not visible within {timeoutInSeconds} seconds. Exception: {ex.Message}");
                }
            }
            return true;
        }

        public static IWebElement WaitUntilElementVisible(IWebDriver driver, By locator, int timeoutInSeconds = 10)
        {
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeoutInSeconds));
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
                //throw new WebDriverTimeoutException(
                //    $"Element '{locator}' was not visible within 20 seconds.", ex);3
                TestContext.WriteLine($"Element '{locator}' was not visible within {timeoutInSeconds} seconds. Exception: {ex.Message}");
                return null;
            }
        }

        public static bool IsDisplayed(IWebDriver driver, By locator, int timeoutInSeconds = 5)
        {
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(x =>
                {
                    try
                    {
                        var element = x.FindElement(locator);
                        return element.Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return false;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }

                });
            }
            catch (WebDriverTimeoutException ex)
            {
                //throw new WebDriverTimeoutException(
                //    $"Element '{locator}' was not visible within 5 seconds.", ex);
                TestContext.WriteLine($"Element '{locator}' was not visible within {timeoutInSeconds} seconds. Exception: {ex.Message}");
                return false;
            }
        }

        public static void WaitAndClick(IWebDriver driver, By locator, int timeoutInSeconds = 10)
        {
            DefaultWait<IWebDriver> fluentWait = new DefaultWait<IWebDriver>(driver)
            {
                Timeout = TimeSpan.FromSeconds(timeoutInSeconds),
                PollingInterval = TimeSpan.FromMilliseconds(500),
                Message = $"Timed out after {timeoutInSeconds}s waiting for locator: {locator}"
            };

            fluentWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException)
            );

            fluentWait.Until(d =>
            {
                var element = d.FindElement(locator);
                if (!element.Displayed || !element.Enabled)
                {
                    return false;
                }

                element.Click();
                return true;
            });
        }

    }
}
