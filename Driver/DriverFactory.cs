using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;

namespace Selenium_POM_2026.Driver
{
    public class DriverFactory
    {
        private static AsyncLocal<IWebDriver> driver = new();
        public static IWebDriver Driver
        {
            get => driver.Value;
            set => driver.Value = value;
        }

        public static IWebDriver InitializeDriver(string browser = "chrome", bool headless = false)
        {
            var selectedBrowser = string.IsNullOrWhiteSpace(browser)
                ? "chrome"
                : browser.Trim().ToLowerInvariant();

            Driver = selectedBrowser switch
            {
                "chrome" => CreateChromeDriver(headless),
                "edge" => CreateEdgeDriver(headless),
                "firefox" => CreateFirefoxDriver(headless),
                _ => throw new ArgumentException($"Browser '{browser}' is not supported.", nameof(browser)),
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
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1920,1080");
            if (headless)
            {
                options.AddArgument("--headless=new");

            }
            var remoteUrl = Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");

            return string.IsNullOrWhiteSpace(remoteUrl)
                ? new ChromeDriver(options)
                : new RemoteWebDriver(new Uri(remoteUrl), options.ToCapabilities(), TimeSpan.FromSeconds(180));
        }

        private static IWebDriver CreateEdgeDriver(bool headless)
        {
            var options = new EdgeOptions();
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1920,1080");
            if (headless)
            {
                options.AddArgument("--headless=new");
            }
            options.AcceptInsecureCertificates = true;

            var remoteUrl = Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");
            return string.IsNullOrWhiteSpace(remoteUrl)
                ? new EdgeDriver(options)
                : new RemoteWebDriver(new Uri(remoteUrl), options.ToCapabilities(), TimeSpan.FromSeconds(180));
        }

        private static IWebDriver CreateFirefoxDriver(bool headless)
        {
            var options = new FirefoxOptions();
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1920,1080");
            options.AcceptInsecureCertificates = true;
            if (headless)
            {
                options.AddArgument("--headless=new");
            }
            options.PageLoadStrategy = PageLoadStrategy.Eager;

            var remoteUrl = Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");
            return string.IsNullOrWhiteSpace(remoteUrl)
                ? new FirefoxDriver(options)
                : new RemoteWebDriver(new Uri(remoteUrl), options.ToCapabilities(), TimeSpan.FromSeconds(180));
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
