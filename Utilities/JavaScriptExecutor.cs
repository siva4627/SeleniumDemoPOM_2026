using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public class JavaScriptExecutor
    {
        public static void ClickElement(IWebDriver driver,IWebElement element)
        {
            IJavaScriptExecutor js =
              (IJavaScriptExecutor)driver;

            js.ExecuteScript("arguments[0].click();",
                element);
        }
        public static void ScrolltoElement(IWebDriver driver, IWebElement element)
        {
            IJavaScriptExecutor js =
              (IJavaScriptExecutor)driver;

            js.ExecuteScript("arguments[0].scrollIntoView(true);",
                element);
        }
    }
}
