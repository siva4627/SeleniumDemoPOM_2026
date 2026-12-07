using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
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
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                options.AddArgument("--window-size=1920,1080");
            }
            var remoteUrl = Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");
            Console.WriteLine(options.BrowserName);

            return string.IsNullOrWhiteSpace(remoteUrl)
                ? new ChromeDriver(options)
                : new RemoteWebDriver(new Uri(remoteUrl), options);

            //return new ChromeDriver(options);
        }

        private static IWebDriver CreateEdgeDriver(bool headless)
        {
            var options = new EdgeOptions();
            if (headless)
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                options.AddArgument("--disable-gpu");
                options.AddArgument("--window-size=1920,1080");
            }
            // Use a dedicated writable profile folder per test/run so profile locks don't kill startup
            //string profileDir = Path.Combine(Path.GetTempPath(), "EdgeProfile_" + Guid.NewGuid().ToString("N"));
            //options.AddArgument($"--user-data-dir={profileDir}");
            //options.AddArgument($@"--user-data-dir=C:\Temp\EdgeProfile_{Guid.NewGuid():N}");
            options.AcceptInsecureCertificates = true;

            var remoteUrl = Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");
            Console.WriteLine(options.BrowserName);
            return string.IsNullOrWhiteSpace(remoteUrl)
                ? new EdgeDriver(options)
                : new RemoteWebDriver(new Uri(remoteUrl), options);

            //return new EdgeDriver(options);
        }

        private static IWebDriver CreateFirefoxDriver(bool headless)
        {
            var options = new FirefoxOptions();
            options.AcceptInsecureCertificates = true;
            if (headless)
            {
                options.AddArgument("-headless");
                options.AddArguments("--width=1920", "--height=1080");
            }
            options.PageLoadStrategy = PageLoadStrategy.Eager;

            var remoteUrl = Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");
            Console.WriteLine(options.BrowserName);
            return string.IsNullOrWhiteSpace(remoteUrl)
                ? new FirefoxDriver(options)
                : new RemoteWebDriver(new Uri(remoteUrl), options);

            //return new FirefoxDriver(options);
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
