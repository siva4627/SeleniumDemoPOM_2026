using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Driver
{
    public class DriverFactory
    {
        private static ThreadLocal<IWebDriver> driver = new();

        public static IWebDriver Driver
        {
            get => driver.Value;
            set => driver.Value = value;
        }

        public static IWebDriver InitializeDriver(string browser)
        {
            Driver = browser.ToLower() switch
            {
                "chrome" => new ChromeDriver(),
                "edge" => new EdgeDriver(),
                "firefox" => new FirefoxDriver(),
                _ => throw new Exception(
                                $"Browser {browser} is not supported"),
            };
            Driver.Manage().Window.Maximize();
            return Driver;
        }

        public static void QuitDriver()
        {
            if (Driver != null)
            {
                Driver.Quit();
                Driver.Dispose();
                Driver = null;
            }
        }
    }
}
