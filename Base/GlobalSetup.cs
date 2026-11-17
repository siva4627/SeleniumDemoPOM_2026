using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Base
{
    [SetUpFixture]
    public class GlobalSetup
    {
        //[OneTimeSetUp]
        public void ClearAllureResults()
        {
            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "../../../allure-results");

            Console.WriteLine($"Path = {path}");
            Console.WriteLine($"Exists = {Directory.Exists(path)}");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                return;
            }

            foreach (var file in Directory.GetFiles(path))
            {
                File.Delete(file);
            }

            File.Copy(
                @"AllureFiles\categories.json",
                Path.Combine(path, "categories.json"),
                true);

            File.Copy(
                @"AllureFiles\environment.properties",
                Path.Combine(path, "environment.properties"),
                true);
        }
    }
}
