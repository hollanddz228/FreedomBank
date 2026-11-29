using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.UiTests.Tests
{
    [TestFixture]
    public abstract class BaseTest
    {
        protected IWebDriver Driver { get; private set; } = null!;
        public static readonly string ScreenshotsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");

        [SetUp]
        public virtual void SetUp()
        {
            var options = new ChromeOptions();
            
            // Запуск в headless режиме для быстроты и стабильности
            // При необходимости можно отключить передав аргумент или изменив флаг
            options.AddArgument("--headless=new");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1920,1080");

            Driver = new ChromeDriver(options);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
            Driver.Manage().Window.Maximize();
        }

        [TearDown]
        public virtual void TearDown()
        {
            try
            {
                var testStatus = TestContext.CurrentContext.Result.Outcome.Status;
                if (testStatus == TestStatus.Failed)
                {
                    var testName = TestContext.CurrentContext.Test.Name;
                    TakeScreenshot($"{testName}_FAILED");
                }
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Ошибка при сохранении скриншота: {ex.Message}");
            }
            finally
            {
                if (Driver != null)
                {
                    try
                    {
                        Driver.Quit();
                    }
                    catch
                    {
                        // Ignore quit errors
                    }
                    Driver.Dispose();
                }
            }
        }

        public string TakeScreenshot(string screenshotName)
        {
            try
            {
                if (Driver is ITakesScreenshot screenshotDriver)
                {
                    Directory.CreateDirectory(ScreenshotsDirectory);
                    var cleanName = string.Join("_", screenshotName.Split(Path.GetInvalidFileNameChars()));
                    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
                    var filePath = Path.Combine(ScreenshotsDirectory, $"{cleanName}_{timestamp}.png");

                    var screenshot = screenshotDriver.GetScreenshot();
                    screenshot.SaveAsFile(filePath);

                    TestContext.AddTestAttachment(filePath, $"Скриншот: {screenshotName}");
                    TestContext.Progress.WriteLine($"[СКРИНШОТ СОХРАНЕН]: {filePath}");
                    return filePath;
                }
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Не удалось создать скриншот: {ex.Message}");
            }
            return string.Empty;
        }
    }
}
