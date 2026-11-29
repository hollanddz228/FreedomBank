using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.UiTests.Pages
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
        {
            Driver = driver ?? throw new ArgumentNullException(nameof(driver));
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        protected IWebElement WaitForElement(By locator)
        {
            return Wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(locator);
                    return el.Displayed ? el : null;
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            })!;
        }

        protected void Click(By locator)
        {
            var element = WaitForElement(locator);
            element.Click();
        }

        protected void SendKeys(By locator, string text, bool clearFirst = true)
        {
            var element = WaitForElement(locator);
            if (clearFirst)
            {
                element.Clear();
            }
            element.SendKeys(text);
        }

        protected string GetText(By locator)
        {
            var element = WaitForElement(locator);
            return element.Text.Trim();
        }

        protected bool WaitForText(By locator, string expectedText)
        {
            try
            {
                return Wait.Until(d =>
                {
                    try
                    {
                        var el = d.FindElement(locator);
                        return el.Displayed && el.Text.Trim().Equals(expectedText, StringComparison.OrdinalIgnoreCase);
                    }
                    catch (NoSuchElementException)
                    {
                        return false;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        protected bool WaitForUrlContains(string partialUrl)
        {
            try
            {
                return Wait.Until(d => d.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                var el = Driver.FindElement(locator);
                return el.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
    }
}
