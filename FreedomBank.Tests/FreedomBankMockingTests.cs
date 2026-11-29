using System;
using System.Collections.Generic;
using Moq;
using NUnit.Framework;

namespace FreedomBank.Tests;

/// <summary>
/// ЛАБОРАТОРНАЯ РАБОТА №10: ИСПОЛЬЗОВАНИЕ ЗАГЛУШЕК И MOCK-ОБЪЕКТОВ
/// Изоляция тестируемого модуля от внешних зависимостей (Moq, Stubs, Mocks, Fakes, Spies, Dummies).
/// Вариант 2: OrderPaymentService (IOrderRepository, IPaymentGateway, INotificationSender).
/// </summary>
[TestFixture]
[Category("Regression")] // ЛР13: весь набор — полный регрессионный прогон
public class FreedomBankMockingTests
{
    // =========================================================================
    // 1. ЗАГЛУШКИ (STUBS): SETUP / RETURNS
    // =========================================================================

    [Test]
    [Category("Smoke")]
    public void ProcessPayment_WhenOrderExistsAndGatewaySucceeds_ReturnsTrueAndSetsOrderPaid()
    {
        // Arrange
        // Создаем моки внешних интерфейсов
        var orderRepoMock = new Mock<IOrderRepository>();
        var paymentGatewayMock = new Mock<IPaymentGateway>();
        var notificationMock = new Mock<INotificationSender>();

        var testOrder = new Order(101, "CUST_777", "client@freedom.kz", 25_000m)
        {
            Status = OrderStatus.Pending
        };

        // Настройка заглушки (Stub): при запросе заказа #101 возвращаем заготовленный объект
        orderRepoMock.Setup(r => r.GetById(101)).Returns(testOrder);

        // Настройка заглушки: при списании денег шлюз возвращает успешную транзакцию
        paymentGatewayMock.Setup(g => g.Charge("CUST_777", 25_000m))
            .Returns(PaymentResult.Successful("TXN-FREEDOM-999"));

        var service = new OrderPaymentService(orderRepoMock.Object, paymentGatewayMock.Object, notificationMock.Object);

        // Act
        bool result = service.ProcessPayment(101);

        // Assert
        Assert.That(result, Is.True, "Метод должен вернуть true при успешной оплате.");
        Assert.That(testOrder.Status, Is.EqualTo(OrderStatus.Paid), "Статус заказа должен обновиться в Paid.");
        Assert.That(testOrder.TransactionId, Is.EqualTo("TXN-FREEDOM-999"), "ID транзакции должен быть сохранен в заказе.");
    }

    [Test]
    [Category("Smoke")]
    public void ProcessPayment_WhenGatewayDeclines_ReturnsFalseAndSetsPaymentFailed()
    {
        // Arrange
        var orderRepoMock = new Mock<IOrderRepository>();
        var paymentGatewayMock = new Mock<IPaymentGateway>();

        var testOrder = new Order(102, "CUST_555", "declined@freedom.kz", 500_000m);

        orderRepoMock.Setup(r => r.GetById(102)).Returns(testOrder);

        // Заглушка возвращает отказ платежа (например, недостаточно средств на счете)
        paymentGatewayMock.Setup(g => g.Charge(It.IsAny<string>(), It.IsAny<decimal>()))
            .Returns(PaymentResult.Failed("INSUFFICIENT_FUNDS", "Недостаточно средств"));

        var service = new OrderPaymentService(orderRepoMock.Object, paymentGatewayMock.Object);

        // Act
        bool result = service.ProcessPayment(102);

        // Assert
        Assert.That(result, Is.False, "Метод должен вернуть false при отказе платежа.");
        Assert.That(testOrder.Status, Is.EqualTo(OrderStatus.PaymentFailed), "Статус заказа должен стать PaymentFailed.");
    }

    [Test]
    public void ProcessPayment_WhenOrderNotFound_ThrowsArgumentException()
    {
        // Arrange
        var orderRepoMock = new Mock<IOrderRepository>();
        var paymentGatewayMock = new Mock<IPaymentGateway>();

        // Репозиторий возвращает null (заказ не найден)
        orderRepoMock.Setup(r => r.GetById(999)).Returns((Order?)null);

        var service = new OrderPaymentService(orderRepoMock.Object, paymentGatewayMock.Object);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => service.ProcessPayment(999));
        Assert.That(ex!.Message, Does.Contain("не найден"));
    }

    // =========================================================================
    // 2. ПРОВЕРКА ВЗАИМОДЕЙСТВИЯ (MOCKS / SPIES): VERIFY, TIMES
    // =========================================================================

    [Test]
    public void ProcessPayment_SuccessfulFlow_VerifiesDependenciesInteractions()
    {
        // Arrange
        var orderRepoMock = new Mock<IOrderRepository>();
        var paymentGatewayMock = new Mock<IPaymentGateway>();
        var notificationMock = new Mock<INotificationSender>();

        var testOrder = new Order(201, "CUST_VIP", "vip@freedom.kz", 100_000m);
        orderRepoMock.Setup(r => r.GetById(201)).Returns(testOrder);
        paymentGatewayMock.Setup(g => g.Charge(testOrder.CustomerId, testOrder.Amount))
            .Returns(PaymentResult.Successful("TXN-VIP-001"));

        var service = new OrderPaymentService(orderRepoMock.Object, paymentGatewayMock.Object, notificationMock.Object);

        // Act
        service.ProcessPayment(201);

        // Assert: проверка поведения и взаимодействия (Verification)
        // 1) Репозиторий должен быть вызван для чтения ровно 1 раз
        orderRepoMock.Verify(r => r.GetById(201), Times.Once, "GetById должен быть вызван ровно один раз.");

        // 2) Шлюз должен списать именно указанную сумму ровно 1 раз
        paymentGatewayMock.Verify(g => g.Charge("CUST_VIP", 100_000m), Times.Once);

        // 3) Заказ со статусом Paid должен быть сохранен в БД ровно 1 раз
        orderRepoMock.Verify(r => r.Update(It.Is<Order>(o => o.Id == 201 && o.Status == OrderStatus.Paid)), Times.Once);

        // 4) Клиенту должно быть отправлено письмо с чеком ровно 1 раз
        notificationMock.Verify(n => n.SendPaymentReceipt("vip@freedom.kz", 201, 100_000m, "TXN-VIP-001"), Times.Once);

        // 5) Уведомление об ошибке НЕ ДОЛЖНО быть вызвано ни разу (Times.Never)
        notificationMock.Verify(n => n.SendPaymentFailureAlert(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void ProcessPayment_WhenOrderAlreadyPaid_NeverCallsPaymentGateway()
    {
        // Arrange
        var orderRepoMock = new Mock<IOrderRepository>();
        var paymentGatewayMock = new Mock<IPaymentGateway>();

        var alreadyPaidOrder = new Order(202, "CUST_ALREADY", "test@freedom.kz", 10_000m)
        {
            Status = OrderStatus.Paid
        };
        orderRepoMock.Setup(r => r.GetById(202)).Returns(alreadyPaidOrder);

        var service = new OrderPaymentService(orderRepoMock.Object, paymentGatewayMock.Object);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => service.ProcessPayment(202));

        // Шлюз платежей НЕ ДОЛЖЕН вызываться повторно (защита от двойного списания)
        paymentGatewayMock.Verify(g => g.Charge(It.IsAny<string>(), It.IsAny<decimal>()), Times.Never);
        orderRepoMock.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
    }

    // =========================================================================
    // 3. МОДЕЛИРОВАНИЕ СБОЕВ ВНЕШНЕЙ ЗАВИСИМОСТИ: THROWS
    // =========================================================================

    [Test]
    public void ProcessPayment_WhenGatewayThrowsNetworkException_HandlesGracefullyAndMarksFailed()
    {
        // Arrange
        var orderRepoMock = new Mock<IOrderRepository>();
        var paymentGatewayMock = new Mock<IPaymentGateway>();
        var notificationMock = new Mock<INotificationSender>();

        var testOrder = new Order(301, "CUST_NETWORK_ERR", "net@freedom.kz", 15_000m);
        orderRepoMock.Setup(r => r.GetById(301)).Returns(testOrder);

        // Моделируем катастрофический сбой внешнего HTTP-шлюза (503 Service Unavailable / Timeout)
        paymentGatewayMock.Setup(g => g.Charge(It.IsAny<string>(), It.IsAny<decimal>()))
            .Throws(new PaymentGatewayException("503 Service Unavailable: Timeout connection to processing bank"));

        var service = new OrderPaymentService(orderRepoMock.Object, paymentGatewayMock.Object, notificationMock.Object);

        // Act & Assert
        // Класс оборачивает исключение в контролируемое OrderProcessingException
        var ex = Assert.Throws<OrderProcessingException>(() => service.ProcessPayment(301));
        Assert.That(ex!.OrderId, Is.EqualTo(301));
        Assert.That(ex.InnerException, Is.TypeOf<PaymentGatewayException>());

        // Проверяем, что в базе заказ надежно зафиксирован как PaymentFailed
        Assert.That(testOrder.Status, Is.EqualTo(OrderStatus.PaymentFailed));
        orderRepoMock.Verify(r => r.Update(It.Is<Order>(o => o.Status == OrderStatus.PaymentFailed)), Times.Once);

        // Проверяем, что клиенту ушло уведомление о сбое
        notificationMock.Verify(n => n.SendPaymentFailureAlert("net@freedom.kz", 301, It.Is<string>(s => s.Contains("503"))), Times.Once);
    }

    // =========================================================================
    // 4. ТЕСТОВЫЕ ДУБЛЕРЫ: DUMMY И SPY
    // =========================================================================

    [Test]
    public void ProcessPayment_DemonstratingDummyObject()
    {
        // DUMMY (Пустышка) — передается только для удовлетворения сигнатуры конструктора,
        // но в данном тесте нас вообще не интересует его поведение.
        var dummyNotificationSender = new Mock<INotificationSender>().Object;

        var repoMock = new Mock<IOrderRepository>();
        var gatewayMock = new Mock<IPaymentGateway>();

        var order = new Order(401, "CUST_DUMMY", "dummy@mail.kz", 500m);
        repoMock.Setup(r => r.GetById(401)).Returns(order);
        gatewayMock.Setup(g => g.Charge(order.CustomerId, order.Amount))
            .Returns(PaymentResult.Successful("TXN-DUMMY"));

        // Передаем dummyNotificationSender в конструктор
        var service = new OrderPaymentService(repoMock.Object, gatewayMock.Object, dummyNotificationSender);

        bool result = service.ProcessPayment(401);
        Assert.That(result, Is.True);
    }

    // =========================================================================
    // 5. РУЧНОЙ FAKE-ОБЪЕКТ VS ДИНАМИЧЕСКИЙ MOCK (ПУНКТ 6 ЗАДАНИЯ)
    // =========================================================================

    [Test]
    public void Comparison_UsingManualFakeObjects()
    {
        // 1. Создаем РУЧНЫЕ Fake-объекты (полностью работающие классы в памяти)
        var fakeRepo = new FakeOrderRepository();
        var fakeGateway = new FakePaymentGateway
        {
            ShouldSucceed = true
        };

        var order = new Order(501, "CUST_FAKE", "fake@freedom.kz", 40_000m);
        fakeRepo.AddOrderForTest(order);

        var service = new OrderPaymentService(fakeRepo, fakeGateway);

        // 2. Выполняем действие
        bool result = service.ProcessPayment(501);

        // 3. Проверка через состояние fake-объектов
        Assert.That(result, Is.True);
        Assert.That(fakeRepo.GetById(501)!.Status, Is.EqualTo(OrderStatus.Paid));
        Assert.That(fakeRepo.UpdateCallsCount, Is.EqualTo(1), "Fake запомнил 1 вызов Update");
        Assert.That(fakeGateway.ChargeHistory.Count, Is.EqualTo(1), "Fake шлюз зафиксировал 1 транзакцию");
        Assert.That(fakeGateway.ChargeHistory[0].Amount, Is.EqualTo(40_000m));
    }

    [Test]
    public void Comparison_UsingDynamicMoqObjects()
    {
        // 2. Тот же самый тест, но на динамическом Moq (без создания отдельных классов!)
        var mockRepo = new Mock<IOrderRepository>();
        var mockGateway = new Mock<IPaymentGateway>();

        var order = new Order(501, "CUST_FAKE", "fake@freedom.kz", 40_000m);
        mockRepo.Setup(r => r.GetById(501)).Returns(order);
        mockGateway.Setup(g => g.Charge("CUST_FAKE", 40_000m)).Returns(PaymentResult.Successful("TXN-MOQ-501"));

        var service = new OrderPaymentService(mockRepo.Object, mockGateway.Object);

        bool result = service.ProcessPayment(501);

        Assert.That(result, Is.True);
        Assert.That(order.Status, Is.EqualTo(OrderStatus.Paid));
        mockRepo.Verify(r => r.Update(It.IsAny<Order>()), Times.Once);
        mockGateway.Verify(g => g.Charge("CUST_FAKE", 40_000m), Times.Once);
    }
}
