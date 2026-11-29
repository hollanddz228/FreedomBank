using System;
using OpenQA.Selenium;

namespace SauceDemo.UiTests.Pages
{
    public class ProductsPage : BasePage
    {
        private readonly By _title = By.ClassName("title");
        private readonly By _cartLink = By.ClassName("shopping_cart_link");
        private readonly By _cartBadge = By.ClassName("shopping_cart_badge");

        public ProductsPage(IWebDriver driver) : base(driver)
        {
        }

        public bool IsLoaded()
        {
            return WaitForText(_title, "Products");
        }

        public string GetPageTitle()
        {
            return GetText(_title);
        }

        public ProductsPage AddProductToCartByName(string productName)
        {
            // Dynamic locator: find the product item with the specific name, then find its "Add to cart" button
            var addToCartLocator = By.XPath(
                $"//div[@class='inventory_item' and .//div[contains(@class,'inventory_item_name') and text()='{productName}']]//button"
            );
            Click(addToCartLocator);
            return this;
        }

        public ProductsPage AddFirstProductToCart()
        {
            var firstAddButton = By.CssSelector(".inventory_item:first-child button.btn_inventory");
            Click(firstAddButton);
            return this;
        }

        public int GetCartItemCount()
        {
            if (!IsElementDisplayed(_cartBadge))
            {
                return 0;
            }
            var text = GetText(_cartBadge);
            return int.TryParse(text, out var count) ? count : 0;
        }

        public CartPage OpenCart()
        {
            Click(_cartLink);
            return new CartPage(Driver);
        }
    }
}
