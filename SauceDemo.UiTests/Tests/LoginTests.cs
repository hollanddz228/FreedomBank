using NUnit.Framework;
using SauceDemo.UiTests.Pages;

namespace SauceDemo.UiTests.Tests
{
    [TestFixture]
    [Category("Authentication")]
    public class LoginTests : BaseTest
    {
        private LoginPage _loginPage = null!;

        [SetUp]
        public override void SetUp()
        {
            base.SetUp();
            _loginPage = new LoginPage(Driver);
            _loginPage.Open();
        }

        [Test]
        [Description("TC-01: Позитивный сценарий входа с валидными учетными данными (standard_user)")]
        public void Login_WithValidCredentials_ShouldNavigateToProductsPage()
        {
            // Act
            var productsPage = _loginPage.LoginSuccessfully("standard_user", "secret_sauce");

            // Assert
            Assert.That(productsPage.IsLoaded(), Is.True, "Страница продуктов должна успешно загрузиться.");
            Assert.That(Driver.Url, Does.Contain("inventory.html"), "URL должен содержать 'inventory.html'.");
            Assert.That(productsPage.GetPageTitle(), Is.EqualTo("Products"), "Заголовок страницы должен быть 'Products'.");
        }

        [Test]
        [Description("TC-02: Негативный сценарий входа с неверным паролем")]
        public void Login_WithInvalidPassword_ShouldDisplayErrorMessage()
        {
            // Act
            _loginPage.LoginExpectingFailure("standard_user", "invalid_password_123");

            // Assert
            Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True, "Сообщение об ошибке должно отображаться.");
            var errorText = _loginPage.GetErrorMessageText();
            Assert.That(errorText, Does.Contain("Username and password do not match any user in this service"),
                "Текст ошибки должен сообщать о несовпадении логина и пароля.");
        }

        [Test]
        [Description("TC-03: Негативный сценарий входа с пустыми полями (логин и пароль)")]
        public void Login_WithEmptyCredentials_ShouldDisplayUsernameRequiredError()
        {
            // Act
            _loginPage.ClickLoginButton();

            // Assert
            Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True, "Сообщение об ошибке должно отображаться.");
            var errorText = _loginPage.GetErrorMessageText();
            Assert.That(errorText, Does.Contain("Username is required"),
                "Текст ошибки должен сообщать, что логин обязателен к заполнению.");
        }

        [Test]
        [Description("TC-04: Негативный сценарий входа с указанным логином, но пустым паролем")]
        public void Login_WithEmptyPassword_ShouldDisplayPasswordRequiredError()
        {
            // Act
            _loginPage.LoginExpectingFailure("standard_user", "");

            // Assert
            Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True, "Сообщение об ошибке должно отображаться.");
            var errorText = _loginPage.GetErrorMessageText();
            Assert.That(errorText, Does.Contain("Password is required"),
                "Текст ошибки должен сообщать, что пароль обязателен к заполнению.");
        }

        [Test]
        [Description("TC-05: Негативный сценарий входа заблокированного пользователя (locked_out_user)")]
        public void Login_WithLockedOutUser_ShouldDisplayUserLockedOutError()
        {
            // Act
            _loginPage.LoginExpectingFailure("locked_out_user", "secret_sauce");

            // Assert
            Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True, "Сообщение об ошибке должно отображаться.");
            var errorText = _loginPage.GetErrorMessageText();
            Assert.That(errorText, Does.Contain("Sorry, this user has been locked out"),
                "Текст ошибки должен сообщать о блокировке учетной записи.");
        }
    }
}
