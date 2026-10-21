using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public static class ScreenshotHelper
    {
        /***
         * A Normal driver screenshot
         */
        public static Screenshot TakeScreenshot(IWebDriver driver, string filename)
        {
            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(filename);
            return screenshot;
        }

        /// <summary>
        /// Take's particular element screenshot    
        /// </summary>
        public static Screenshot TakeElementScreenshot(IWebElement webElement, string filename)
        {
            Screenshot screenshot = ((ITakesScreenshot)webElement).GetScreenshot();
            screenshot.SaveAsFile(filename);
            return screenshot;
        }

    }
}
