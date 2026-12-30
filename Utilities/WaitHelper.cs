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
            By form = By.CssSelector("form.oxd-form");
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeoutInSeconds))
                {
                    PollingInterval = TimeSpan.FromMilliseconds(250)
                };

                return wait.Until(x =>
                {
                    try
                    {
                        var spinners = x.FindElements(formSpinner);
                        bool noSpinnerVisible = spinners.Count == 0 || spinners.All(s => !s.Displayed);
                        bool hasForm = x.FindElements(form).Any(b => b.Displayed);

                        return noSpinnerVisible && hasForm;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException ex)
            {
                TestContext.WriteLine($"Element was not visible within {timeoutInSeconds} seconds. Exception: {ex.Message}");
                return false;
            }
        }

        public static bool WaitTableSpinnerToDisappear(IWebDriver driver, int timeoutInSeconds = 20)
        {
            By tableSpinner = By.XPath("//div[@class='oxd-table-loader'] //div[@class='oxd-loading-spinner']");
            By tableBody = By.XPath("//div[@class='oxd-table-body']");
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(timeoutInSeconds))
                {
                    PollingInterval = TimeSpan.FromMilliseconds(250)
                };

                return wait.Until(x =>
                {
                    try
                    {
                        var spinners = x.FindElements(tableSpinner);
                        bool noSpinnerVisible = spinners.Count == 0 || spinners.All(s => !s.Displayed);
                        bool hasTableBody = x.FindElements(tableBody).Any(b => b.Displayed);

                        return noSpinnerVisible && hasTableBody;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException ex)
            {
                TestContext.WriteLine($"Table spinner did not disappear within {timeoutInSeconds} seconds. Exception: {ex.Message}");
                return false;
            }

        }

        public static IWebElement WaitUntilElementVisible(IWebDriver driver, By locator, int timeoutInSeconds = 15)
        {
            try
            {
                DefaultWait<IWebDriver> wait = new(driver)
                {
                    Timeout = TimeSpan.FromSeconds(timeoutInSeconds),
                    PollingInterval = TimeSpan.FromMilliseconds(500),
                    Message = $"Timed out after {timeoutInSeconds}s waiting for locator: {locator}"
                };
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
                TestContext.WriteLine($"Element '{locator}' was not visible within {timeoutInSeconds} seconds. Exception: {ex.Message}");
                return null;
            }
        }

        public static bool IsDisplayed(IWebDriver driver, By locator, int timeoutInSeconds = 15)
        {
            try
            {
                DefaultWait<IWebDriver> wait = new(driver)
                {
                    Timeout = TimeSpan.FromSeconds(timeoutInSeconds),
                    PollingInterval = TimeSpan.FromMilliseconds(10),
                    Message = $"Timed out after {timeoutInSeconds}s waiting for locator: {locator}"
                };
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
