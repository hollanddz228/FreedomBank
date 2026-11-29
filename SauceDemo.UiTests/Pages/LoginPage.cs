using System;
using OpenQA.Selenium;

namespace SauceDemo.UiTests.Pages
{
    public class LoginPage : BasePage
    {
        public const string Url = "https://www.saucedemo.com/";

        private readonly By _usernameInput = By.Id("user-name");
        private readonly By _passwordInput = By.Id("password");
        private readonly By _loginButton = By.Id("login-button");
        private readonly By _errorMessage = By.CssSelector("[data-test='error']");

        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        public LoginPage Open()
        {
            Driver.Navigate().GoToUrl(Url);
            WaitForElement(_loginButton);
            return this;
        }

        public LoginPage EnterUsername(string username)
        {
            SendKeys(_usernameInput, username);
            return this;
        }

        public LoginPage EnterPassword(string password)
        {
            SendKeys(_passwordInput, password);
            return this;
        }

        public void ClickLoginButton()
        {
            Click(_loginButton);
        }

        public ProductsPage LoginSuccessfully(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLoginButton();
            return new ProductsPage(Driver);
        }

        public LoginPage LoginExpectingFailure(string username, string password)
        {
            if (!string.IsNullOrEmpty(username))
            {
                EnterUsername(username);
            }
            if (!string.IsNullOrEmpty(password))
            {
                EnterPassword(password);
            }
            ClickLoginButton();
            return this;
        }

        public string GetErrorMessageText()
        {
            return GetText(_errorMessage);
        }

        public bool IsErrorMessageDisplayed()
        {
            return IsElementDisplayed(_errorMessage);
        }
    }
}
