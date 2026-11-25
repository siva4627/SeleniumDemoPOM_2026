using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Config
{
    public class Config
    {
        public static string Browser =>
        TestContext.Parameters["Browser"] ?? "chrome";

        public static bool Headless =>
        //bool.Parse(TestContext.Parameters["Headless"]);
        bool.TryParse(TestContext.Parameters["Headless"], out bool result) && result;
    }
}
