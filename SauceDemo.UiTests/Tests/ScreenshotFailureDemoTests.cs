using NUnit.Framework;
using SauceDemo.UiTests.Pages;

namespace SauceDemo.UiTests.Tests
{
    [TestFixture]
    [Category("Demonstration")]
    public class ScreenshotFailureDemoTests : BaseTest
    {
        [Test]
        [Explicit("Запускается по требованию для демонстрации создания скриншота при сбое теста в [TearDown]")]
        [Description("Демонстрационный тест: проверка сохранения снимка экрана в TearDown при обнаружении несовпадения ожидаемого и фактического результата")]
        public void Demonstration_FailedTest_CapturesScreenshotAutomatically()
        {
            var loginPage = new LoginPage(Driver);
            loginPage.Open();

            // Специально вводим неверные данные и ожидаем ложный результат для демонстрации фиксации дефекта/снимка экрана
            loginPage.EnterUsername("standard_user");
            loginPage.EnterPassword("wrong_password");
            loginPage.ClickLoginButton();

            // Проверяем утверждение, которое упадет, чтобы сработал механизм создания скриншота в TearDown
            Assert.That(Driver.Url, Does.Contain("inventory.html"), 
                "ДЕМОНСТРАЦИОННЫЙ СБОЙ: Авторизация с неверным паролем не должна переводить в каталог. Проверяется сохранение скриншота при падении.");
        }
    }
}
