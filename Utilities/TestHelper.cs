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

        public static string GetToast(IWebDriver driver, By locator)
        {
            WebDriverWait wait = new(driver, TimeSpan.FromSeconds(5));
            var toast = wait.Until(drv =>
            {
                try
                {
                    var element = drv.FindElement(locator);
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
            return toast.Text;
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
