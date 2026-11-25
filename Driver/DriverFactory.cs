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

        public static IWebDriver InitializeDriver()
        {
            Driver = Config.Config.Browser.ToLower() switch
            {
                "chrome" => new ChromeDriver(),
                "edge" => new EdgeDriver(),
                "firefox" => new FirefoxDriver(),
                _ => throw new Exception(
                                $"Browser is not supported"),
            };
            Driver.Manage().Window.Maximize();
            return Driver;
        }

        public static IWebDriver InitializeDriver(bool headless = false)
        {
            Driver = Config.Config.Browser.ToLowerInvariant() switch
            {
                "chrome" => CreateChromeDriver(headless),
                "edge" => CreateEdgeDriver(headless),
                "firefox" => CreateFirefoxDriver(headless),
                _ => throw new ArgumentException(
                    $"Browser is not supported"),
            };

            if (!headless)
            {
                Driver.Manage().Window.Maximize();
            }

            return Driver;
        }

        private static IWebDriver CreateChromeDriver(bool headless)
        {
            var options = new ChromeOptions();
            if (headless)
                options.AddArgument("--headless=new");

            return new ChromeDriver(options);
        }

        private static IWebDriver CreateEdgeDriver(bool headless)
        {
            var options = new EdgeOptions();
            if (headless)
                options.AddArgument("--headless=new");

            return new EdgeDriver(options);
        }

        private static IWebDriver CreateFirefoxDriver(bool headless)
        {
            var options = new FirefoxOptions();
            if (headless)
                options.AddArgument("-headless");

            return new FirefoxDriver(options);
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
