using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
using OpenQA.Selenium;
using Selenium_POM_2026.Driver;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.Base
{
    public class BaseTest
    {
        //[OneTimeSetUp]
        //public void ClearAllureResults()
        //{
        //    string path = Path.Combine(
        //        Directory.GetCurrentDirectory(),
        //        "../../../allure-results");

        //    Console.WriteLine($"Path = {path}");
        //    Console.WriteLine($"Exists = {Directory.Exists(path)}");
        //    if (!Directory.Exists(path))
        //    {
        //        Directory.CreateDirectory(path);
        //        return;
        //    }

        //    foreach (var file in Directory.GetFiles(path))
        //    {
        //        File.Delete(file);
        //    }

        //    File.Copy(
        //        @"AllureFiles\categories.json",
        //        Path.Combine(path, "categories.json"),
        //        true);

        //    File.Copy(
        //        @"AllureFiles\environment.properties",
        //        Path.Combine(path, "environment.properties"),
        //        true);

        //    //string envFile = Path.Combine(path, "environment.properties");
        //    //File.WriteAllText(envFile,
        //    //    @"Environment=QA
        //    //    Browser=Chrome
        //    //    BrowserVersion=141
        //    //    ApplicationVersion=5.2.1
        //    //    ExecutedBy=Siva");
        //}

        [SetUp]
        public void Setup()
        {
            DriverFactory.InitializeDriver(ConfigReader.Browser);
            DriverFactory.Driver.Navigate().GoToUrl(ConfigReader.BaseUrl);
            var locator = By.XPath("//button[@type='submit']");
            WaitaHelper.ExplicitWait(DriverFactory.Driver, 45);
            //WaitaHelper.WaitUntilElementVisible(DriverFactory.Driver,locator);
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
                //AllureApi.AddAttachment(
                //    "Browser Log",
                //    "text/plain",
                //    File.ReadAllBytes(logs)
                //);
                TestContext.WriteLine(
                    $"Test Failed : {testName}");
            }
            DriverFactory.QuitDriver();
        }  
    }
}
