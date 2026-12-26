using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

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

        public static string GetToast(IWebDriver driver, By locator, int timeoutInSeconds = 15)
        {
            DefaultWait<IWebDriver> wait = new(driver)
            {
                Timeout = TimeSpan.FromSeconds(timeoutInSeconds),
                PollingInterval = TimeSpan.FromMilliseconds(250),
                Message = $"Timed out after {timeoutInSeconds}s waiting for toast locator: {locator}"
            };

            return wait.Until(drv =>
            {
                try
                {
                    var element = drv.FindElement(locator);
                    if (!element.Displayed)
                    {
                        return null;
                    }

                    var text = element.Text?.Trim();
                    return string.IsNullOrEmpty(text) ? null : text;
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


        public static string GetRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
