using System;
using OpenQA.Selenium;

namespace SauceDemo.UiTests.Pages
{
    public class CheckoutStepOnePage : BasePage
    {
        private readonly By _title = By.ClassName("title");
        private readonly By _firstNameInput = By.Id("first-name");
        private readonly By _lastNameInput = By.Id("last-name");
        private readonly By _postalCodeInput = By.Id("postal-code");
        private readonly By _continueButton = By.Id("continue");
        private readonly By _errorMessage = By.CssSelector("[data-test='error']");

        public CheckoutStepOnePage(IWebDriver driver) : base(driver)
        {
        }

        public bool IsLoaded()
        {
            return WaitForText(_title, "Checkout: Your Information");
        }

        public CheckoutStepOnePage EnterInformation(string firstName, string lastName, string postalCode)
        {
            SendKeys(_firstNameInput, firstName);
            SendKeys(_lastNameInput, lastName);
            SendKeys(_postalCodeInput, postalCode);
            return this;
        }

        public CheckoutStepTwoPage ClickContinue()
        {
            Click(_continueButton);
            return new CheckoutStepTwoPage(Driver);
        }

        public string GetErrorMessage()
        {
            return GetText(_errorMessage);
        }
    }

    public class CheckoutStepTwoPage : BasePage
    {
        private readonly By _title = By.ClassName("title");
        private readonly By _itemNames = By.ClassName("inventory_item_name");
        private readonly By _subtotalLabel = By.ClassName("summary_subtotal_label");
        private readonly By _totalLabel = By.ClassName("summary_total_label");
        private readonly By _finishButton = By.Id("finish");

        public CheckoutStepTwoPage(IWebDriver driver) : base(driver)
        {
        }

        public bool IsLoaded()
        {
            return WaitForText(_title, "Checkout: Overview");
        }

        public string GetTotalText()
        {
            return GetText(_totalLabel);
        }

        public CheckoutCompletePage ClickFinish()
        {
            Click(_finishButton);
            return new CheckoutCompletePage(Driver);
        }
    }

    public class CheckoutCompletePage : BasePage
    {
        private readonly By _title = By.ClassName("title");
        private readonly By _completeHeader = By.ClassName("complete-header");
        private readonly By _completeText = By.ClassName("complete-text");
        private readonly By _backHomeButton = By.Id("back-to-products");

        public CheckoutCompletePage(IWebDriver driver) : base(driver)
        {
        }

        public bool IsLoaded()
        {
            return WaitForText(_title, "Checkout: Complete!");
        }

        public string GetCompleteHeader()
        {
            return GetText(_completeHeader);
        }

        public string GetCompleteText()
        {
            return GetText(_completeText);
        }

        public ProductsPage ClickBackHome()
        {
            Click(_backHomeButton);
            return new ProductsPage(Driver);
        }
    }
}
