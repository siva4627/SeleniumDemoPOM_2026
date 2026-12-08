using OpenQA.Selenium;

namespace Selenium_POM_2026.Base
{
    public class BasePage
    {
        protected readonly IWebDriver driver;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
        }
    }
}
