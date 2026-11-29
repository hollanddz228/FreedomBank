using System;
using System.Collections.Generic;

namespace FreedomBank;

// ============================================================================
// ЛАБОРАТОРНАЯ РАБОТА №10: ИСПОЛЬЗОВАНИЕ ЗАГЛУШЕК И MOCK-ОБЪЕКТОВ (ТЕСТОВЫЕ ДУБЛЕРЫ)
// ВАРИАНТ 2: Сервис оплаты заказов FreedomBank (IPaymentGateway, IOrderRepository)
// ============================================================================

/// <summary>
/// Статус обработки заказа.
/// </summary>
public enum OrderStatus
{
    Pending,        // Ожидает оплаты
    Paid,           // Успешно оплачен
    PaymentFailed,  // Ошибка платежа
    Refunded,       // Возврат средств выполнен
    Cancelled       // Отменен
}

/// <summary>
/// Доменная сущность заказа в интернет-банке FreedomBank.
/// </summary>
public class Order
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string? TransactionId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Order() { }

    public Order(int id, string customerId, string customerEmail, decimal amount)
    {
        Id = id;
        CustomerId = customerId;
        CustomerEmail = customerEmail;
        Amount = amount;
        Status = OrderStatus.Pending;
    }
}

/// <summary>
/// Результат выполнения операции во внешнем платежном шлюзе.
/// </summary>
public class PaymentResult
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }

    public static PaymentResult Successful(string transactionId) =>
        new() { Success = true, TransactionId = transactionId };

    public static PaymentResult Failed(string errorCode, string errorMessage) =>
        new() { Success = false, ErrorCode = errorCode, ErrorMessage = errorMessage };
}

/// <summary>
/// Исключение при ошибке соединения с платежным шлюзом (сетевые сбои, 503, таймауты).
/// </summary>
public class PaymentGatewayException : Exception
{
    public PaymentGatewayException(string message) : base(message) { }
    public PaymentGatewayException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Ошибка доменного уровня при обработке заказа.
/// </summary>
public class OrderProcessingException : Exception
{
    public int OrderId { get; }

    public OrderProcessingException(int orderId, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        OrderId = orderId;
    }
}

// ============================================================================
// ИНТЕРФЕЙСЫ ВНЕШНИХ ЗАВИСИМОСТЕЙ (ДЛЯ ВНЕДРЕНИЯ ЧЕРЕЗ КОНСТРУКТОР / DI)
// ============================================================================

/// <summary>
/// Интерфейс репозитория заказов (в реальности обращается к базе данных PostgreSQL/MS SQL).
/// </summary>
public interface IOrderRepository
{
    Order? GetById(int orderId);
    void Save(Order order);
    void Update(Order order);
    IEnumerable<Order> GetAll();
}

/// <summary>
/// Интерфейс внешнего платежного шлюза (Processing Gateway, например Visa/Mastercard/Kaspi/FreedomPay).
/// </summary>
public interface IPaymentGateway
{
    PaymentResult Charge(string customerId, decimal amount);
    bool Refund(string transactionId, decimal amount);
}

/// <summary>
/// Интерфейс сервиса уведомлений (email/SMS/push клиенту).
/// </summary>
public interface INotificationSender
{
    void SendPaymentReceipt(string email, int orderId, decimal amount, string transactionId);
    void SendPaymentFailureAlert(string email, int orderId, string reason);
}

// ============================================================================
// КЛАСС БИЗНЕС-ЛОГИКИ С ВНЕДРЕНИЕМ ЗАВИСИМОСТЕЙ (DEPENDENCY INJECTION)
// ============================================================================

/// <summary>
/// Сервис оплаты заказов FreedomBank. Изолирован от внешних баз данных и сети через интерфейсы.
/// </summary>
public class OrderPaymentService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentGateway _paymentGateway;
    private readonly INotificationSender? _notificationSender;

    /// <summary>
    /// Зависимости передаются через конструктор (Constructor Injection).
    /// </summary>
    public OrderPaymentService(
        IOrderRepository orderRepository,
        IPaymentGateway paymentGateway,
        INotificationSender? notificationSender = null)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _paymentGateway = paymentGateway ?? throw new ArgumentNullException(nameof(paymentGateway));
        _notificationSender = notificationSender; // Dummy/опциональная зависимость
    }

    /// <summary>
    /// Проведение оплаты заказа с изоляцией от шлюза и БД.
    /// </summary>
    public bool ProcessPayment(int orderId)
    {
        if (orderId <= 0)
            throw new ArgumentOutOfRangeException(nameof(orderId), "ID заказа должен быть положительным числом.");

        // 1. Получение заказа из репозитория (в тестах это Stub)
        var order = _orderRepository.GetById(orderId);
        if (order == null)
            throw new ArgumentException($"Заказ с ID {orderId} не найден в системе.");

        // 2. Валидация состояния
        if (order.Status == OrderStatus.Paid)
            throw new InvalidOperationException($"Заказ #{orderId} уже был успешно оплачен ранее.");

        if (order.Amount <= 0)
            throw new InvalidOperationException($"Заказ #{orderId} имеет некорректную сумму ({order.Amount} KZT).");

        // 3. Вызов платежного шлюза с защитой от сбоев сети (Throws simulation)
        PaymentResult paymentResult;
        try
        {
            paymentResult = _paymentGateway.Charge(order.CustomerId, order.Amount);
        }
        catch (Exception ex)
        {
            // Корректная обработка сбоя внешней зависимости: фиксируем статус сбоя и не роняем приложение
            order.Status = OrderStatus.PaymentFailed;
            _orderRepository.Update(order);
            _notificationSender?.SendPaymentFailureAlert(order.CustomerEmail, order.Id, $"Сбой платежного шлюза: {ex.Message}");
            throw new OrderProcessingException(orderId, $"Внешний платежный шлюз недоступен: {ex.Message}", ex);
        }

        // 4. Анализ результата платежа
        if (paymentResult.Success && !string.IsNullOrWhiteSpace(paymentResult.TransactionId))
        {
            order.Status = OrderStatus.Paid;
            order.TransactionId = paymentResult.TransactionId;
            _orderRepository.Update(order);

            // Отправка квитанции клиенту
            _notificationSender?.SendPaymentReceipt(order.CustomerEmail, order.Id, order.Amount, paymentResult.TransactionId);
            return true;
        }
        else
        {
            order.Status = OrderStatus.PaymentFailed;
            _orderRepository.Update(order);

            string reason = paymentResult.ErrorMessage ?? "Платеж отклонен банком-эмитентом.";
            _notificationSender?.SendPaymentFailureAlert(order.CustomerEmail, order.Id, reason);
            return false;
        }
    }

    /// <summary>
    /// Возврат средств по оплаченному заказу.
    /// </summary>
    public bool RefundPayment(int orderId)
    {
        var order = _orderRepository.GetById(orderId);
        if (order == null)
            throw new ArgumentException($"Заказ с ID {orderId} не найден.");

        if (order.Status != OrderStatus.Paid || string.IsNullOrEmpty(order.TransactionId))
            throw new InvalidOperationException($"Нельзя вернуть заказ #{orderId}: он не оплачен.");

        bool refunded = _paymentGateway.Refund(order.TransactionId, order.Amount);
        if (refunded)
        {
            order.Status = OrderStatus.Refunded;
            _orderRepository.Update(order);
            return true;
        }

        return false;
    }
}

// ============================================================================
// РУЧНОЙ FAKE-ОБЪЕКТ (ДЛЯ СРАВНЕНИЯ С ДИНАМИЧЕСКИМ MOQ В ПУНКТЕ 6 ЗАДАНИЯ)
// ============================================================================

/// <summary>
/// Fake-репозиторий (Fake Object): полноценно рабочая реализация хранилища
/// в оперативной памяти (In-Memory Dictionary) без подключения к реальной СУБД.
/// </summary>
public class FakeOrderRepository : IOrderRepository
{
    private readonly Dictionary<int, Order> _storage = new();

    public int SaveCallsCount { get; private set; }
    public int UpdateCallsCount { get; private set; }

    public void AddOrderForTest(Order order)
    {
        _storage[order.Id] = order;
    }

    public Order? GetById(int orderId)
    {
        return _storage.TryGetValue(orderId, out var order) ? order : null;
    }

    public void Save(Order order)
    {
        SaveCallsCount++;
        _storage[order.Id] = order;
    }

    public void Update(Order order)
    {
        UpdateCallsCount++;
        _storage[order.Id] = order;
    }

    public IEnumerable<Order> GetAll() => _storage.Values;
}

/// <summary>
/// Fake-платежный шлюз: упрощенная рабочая имитация внешнего шлюза.
/// </summary>
public class FakePaymentGateway : IPaymentGateway
{
    public bool ShouldSucceed { get; set; } = true;
    public Exception? ExceptionToThrow { get; set; }
    public List<(string CustomerId, decimal Amount)> ChargeHistory { get; } = new();

    public PaymentResult Charge(string customerId, decimal amount)
    {
        if (ExceptionToThrow != null)
            throw ExceptionToThrow;

        ChargeHistory.Add((customerId, amount));

        return ShouldSucceed
            ? PaymentResult.Successful($"FAKE-TX-{Guid.NewGuid().ToString()[..8]}")
            : PaymentResult.Failed("DECLINED", "Fake: недостаточно средств");
    }

    public bool Refund(string transactionId, decimal amount) => ShouldSucceed;
}
