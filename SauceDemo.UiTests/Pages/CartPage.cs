using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;

namespace SauceDemo.UiTests.Pages
{
    public class CartPage : BasePage
    {
        private readonly By _title = By.ClassName("title");
        private readonly By _itemNames = By.ClassName("inventory_item_name");
        private readonly By _checkoutButton = By.Id("checkout");

        public CartPage(IWebDriver driver) : base(driver)
        {
        }

        public bool IsLoaded()
        {
            return WaitForText(_title, "Your Cart");
        }

        public List<string> GetItemNames()
        {
            WaitForElement(_title);
            var elements = Driver.FindElements(_itemNames);
            return elements.Select(e => e.Text.Trim()).ToList();
        }

        public CheckoutStepOnePage ProceedToCheckout()
        {
            Click(_checkoutButton);
            return new CheckoutStepOnePage(Driver);
        }
    }
}
