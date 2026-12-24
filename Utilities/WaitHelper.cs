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

        public static bool WaitFormSpinnerToDisappear(IWebDriver driver)
        {
            By formSpinner = By.XPath("//div[@class='oxd-form-loader'] //div[@class='oxd-loading-spinner']");
            if (IsDisplayed(driver, formSpinner))
            {
                try
                {
                    WebDriverWait wait = new(driver, TimeSpan.FromSeconds(20));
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
                    TestContext.WriteLine($"Element was not visible within 20 seconds. Exception: {ex.Message}");
                }
            }
            return true;
        }

        public static bool WaitTableSpinnerToDisappear(IWebDriver driver)
        {
            By formSpinner = By.XPath("//div[@class='oxd-table-loader'] //div[@class='oxd-loading-spinner']");
            if (IsDisplayed(driver, formSpinner))
            {
                try
                {
                    WebDriverWait wait = new(driver, TimeSpan.FromSeconds(20));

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
                    TestContext.WriteLine($"Element was not visible within 20 seconds. Exception: {ex.Message}");
                }
            }
            return true;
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
                //throw new WebDriverTimeoutException(
                //    $"Element '{locator}' was not visible within 20 seconds.", ex);3
                TestContext.WriteLine($"Element '{locator}' was not visible within 20 seconds. Exception: {ex.Message}");
                return null;
            }
        }

        public static bool IsDisplayed(IWebDriver driver, By locator)
        {
            try
            {
                WebDriverWait wait = new(driver, TimeSpan.FromSeconds(5));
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
                TestContext.WriteLine($"Element '{locator}' was not visible within 5 seconds. Exception: {ex.Message}");
                return false;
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
