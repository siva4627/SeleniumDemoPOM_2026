using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Models
{
    public class DataProvider
    {
        public static object[] LoginData =
        {
            new object[] { "Admin", "admin123" },
            new object[] { "Admin", "admin123" },
            new object[] { "Admin", "admin123" }
        };

        public static IEnumerable<object[]> GetLoginData()
        {
            yield return new object[] { "Admin", "admin123" };
            yield return new object[] { "Admin", "admin123" };
            yield return new object[] { "Admin", "admin123" };
        }

        public static IEnumerable<TestCaseData> TestLoginData()
        {
            yield return new TestCaseData("Admin", "admin123").SetCategory("smoke");
            //yield return new TestCaseData("Admin", "admin123").SetCategory("smoke");
            //yield return new TestCaseData("Admin", "admin123").SetCategory("smoke");
        }
    }
}
