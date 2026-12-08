using NUnit.Framework;

namespace Selenium_POM_2026.Config
{
    public class Config
    {
        public static string Browser =>
        TestContext.Parameters["Browser"] ?? "firefox";

        public static bool Headless =>
        bool.TryParse(TestContext.Parameters["Headless"], out bool result) && result;
    }
}
