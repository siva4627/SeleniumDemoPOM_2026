using Allure.Net.Commons;
using NUnit.Framework;
using OpenQA.Selenium;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Base
{
    public class BaseTest
    {
        [SetUp]
        public void Setup()
        {
            Console.WriteLine($"Thread Before Driver Init : {Environment.CurrentManagedThreadId}");
            DriverFactory.InitializeDriver(headless: Config.Config.Headless);
            AllureApi.AddTestParameter("Browser", Config.Config.Browser);
            DriverFactory.Driver.Navigate().GoToUrl(ConfigReader.BaseUrl);
            By locator = By.XPath("//button[@type='submit']");
            WaitHelper.WaitUntilElementVisible(DriverFactory.Driver, locator);
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            Console.WriteLine(status);
            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                var testName = TestContext.CurrentContext.Test.Name;
                string folder = Path.GetFullPath(
                    Path.Combine(TestContext.CurrentContext.TestDirectory,
                    "..",
                    "..",
                    "..",
                    "Screenshots"));
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, $"{testName}_{Guid.NewGuid()}.png");
                Screenshot ss = ScreenshotHelper.TakeScreenshot(DriverFactory.Driver, path);
                TestContext.WriteLine(TestContext.CurrentContext.Result.Message);

                AllureApi.AddAttachment(
                    "FailureScreenshot",
                    "image/png",
                    path);
                var logs = DriverFactory.Driver.Manage().Logs;
                TestContext.WriteLine(
                    $"Test Failed : {testName}");
                TestContext.WriteLine(
                    $"driver logs : {logs}");
            }
            DriverFactory.QuitDriver();
        }
    }
}
