using NUnit.Framework;
using SauceDemo.UiTests.Pages;

namespace SauceDemo.UiTests.Tests
{
    [TestFixture]
    [Category("E2E_Order")]
    public class CheckoutTests : BaseTest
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
        [Description("TC-06: Полный E2E сценарий покупки: авторизация -> выбор товара -> корзина -> оформление -> подтверждение заказа")]
        public void E2E_CompleteOrderWorkflow_ShouldSucceed()
        {
            // 1. Авторизация
            var productsPage = _loginPage.LoginSuccessfully("standard_user", "secret_sauce");
            Assert.That(productsPage.IsLoaded(), Is.True, "Каталог продуктов должен быть открыт.");

            // 2. Добавление товара в корзину
            const string targetProduct = "Sauce Labs Backpack";
            productsPage.AddProductToCartByName(targetProduct);
            Assert.That(productsPage.GetCartItemCount(), Is.EqualTo(1), "Количество товаров в бейдже корзины должно быть 1.");

            // Снимок экрана после добавления в корзину для отчета
            TakeScreenshot("E2E_01_ProductAdded");

            // 3. Переход в корзину и верификация товара
            var cartPage = productsPage.OpenCart();
            Assert.That(cartPage.IsLoaded(), Is.True, "Корзина должна быть открыта.");
            var itemsInCart = cartPage.GetItemNames();
            Assert.That(itemsInCart, Does.Contain(targetProduct), $"Корзина должна содержать товар '{targetProduct}'.");

            // 4. Переход к оформлению заказа (Step 1)
            var stepOnePage = cartPage.ProceedToCheckout();
            Assert.That(stepOnePage.IsLoaded(), Is.True, "Должна открыться форма ввода данных покупателя.");

            // 5. Заполнение контактных данных
            stepOnePage.EnterInformation("Abylaikhan", "Tabidulla", "050000");
            TakeScreenshot("E2E_02_InformationFilled");

            // 6. Переход к обзору заказа (Step 2)
            var stepTwoPage = stepOnePage.ClickContinue();
            Assert.That(stepTwoPage.IsLoaded(), Is.True, "Должна открыться страница с обзором заказа (Overview).");
            var totalText = stepTwoPage.GetTotalText();
            Assert.That(totalText, Does.Contain("Total: $"), "Должна отображаться итоговая стоимость заказа.");

            // 7. Финализация заказа
            var completePage = stepTwoPage.ClickFinish();
            Assert.That(completePage.IsLoaded(), Is.True, "Должна открыться страница завершения заказа (Complete).");

            var header = completePage.GetCompleteHeader();
            Assert.That(header, Is.EqualTo("Thank you for your order!"), "Заголовок должен содержать благодарность за заказ.");

            // Финальный снимок экрана успешного заказа для отчета
            TakeScreenshot("E2E_03_OrderCompleted");
        }

        [Test]
        [Description("TC-07: Негативный сценарий оформления заказа без заполнения имени покупателя")]
        public void Checkout_WithEmptyFirstName_ShouldDisplayValidationError()
        {
            // 1. Авторизация и добавление товара
            var productsPage = _loginPage.LoginSuccessfully("standard_user", "secret_sauce");
            productsPage.AddFirstProductToCart();

            // 2. Переход в корзину и нажатие Checkout
            var cartPage = productsPage.OpenCart();
            var stepOnePage = cartPage.ProceedToCheckout();

            // 3. Попытка нажать Continue с пустыми полями
            stepOnePage.ClickContinue();

            // 4. Проверка ошибки валидации формы
            var error = stepOnePage.GetErrorMessage();
            Assert.That(error, Does.Contain("Error: First Name is required"),
                "При незаполненном имени должно отображаться соответствующее сообщение об ошибке.");
        }
    }
}
