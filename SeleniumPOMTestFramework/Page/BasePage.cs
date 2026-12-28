using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SeleniumPOMTestFramework.Page
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        protected IWebElement WaitAndFind(By locator) =>
            Wait.Until(driver =>
        {
            IWebElement element = driver.FindElement(locator);
            return element.Displayed ? element : null;
        });


        protected void Click(By locator) =>
            Wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(locator);
                if (element.Displayed && element.Enabled)
                {
                    element.Click();
                    return true;
                }
                return false;
            });

        protected void Type(By locator, string text)
        {
            IWebElement element = WaitAndFind(locator);
            element.Clear();
            element.SendKeys(text);
        }
    }
}
