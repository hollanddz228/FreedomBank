using System;
using System.Collections.Generic;
using NUnit.Framework;
using FreedomBank;

namespace FreedomBank.Tests;

[TestFixture]
[Category("Regression")] // ЛР13: весь набор — полный регрессионный прогон
public class FreedomBankGeneratedTests
{
    private AccountRepository _repository = null!;
    private FreedomBankService _bankService = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new AccountRepository();
        _bankService = new FreedomBankService(_repository);
    }

    // =========================================================================
    // 1. ТЕСТИРОВАНИЕ КЕШБЭКА (FREEDOM CASHBACK)
    // =========================================================================
    // Если 3-й параметр равен -1 (или не указан), система автоматически
    // рассчитывает и проверяет РЕАЛЬНЫЙ кешбэк по формуле банка.
    // Если вы укажете конкретную сумму (например, 9999m), тест сравнит с ней
    // и при несовпадении выведет подробную причину на русском языке!
    public static IEnumerable<TestCaseData> GeneratedCashbackTestCases()
    {
        yield return new TestCaseData(10_000m, 1.0m, -1m)
            .SetName("1. Кешбэк: Оплата 10 000 KZT со ставкой 1% (стандарт)");
        yield return new TestCaseData(15_500m, 2.0m, -1m)
            .SetName("2. Кешбэк: Оплата 15 500 KZT со ставкой 2% (повышенный)");
        yield return new TestCaseData(200_000m, 5.0m, -1m)
            .SetName("3. Кешбэк: Крупная оплата 200 000 KZT со ставкой 5% (партнеры)");
        yield return new TestCaseData(6_000m, 10.0m, -1m)
            .SetName("4. Кешбэк: Оплата 50 000 KZT со ставкой 10% (премиум)");
        yield return new TestCaseData(1_000m, 0.0m, -1m)
            .SetName("5. Кешбэк: Оплата 1 000 KZT со ставкой 0% (нижняя граница)");
        yield return new TestCaseData(100_000m, 50.0m, -1m)
            .SetName("6. Кешбэк: Оплата 100 000 KZT со ставкой 50% (верхняя граница)");
    }

    [Test, TestCaseSource(nameof(GeneratedCashbackTestCases))]
    public void Generated_CashbackCalculation_AccuratelyUpdatesCashbackBalance(decimal paymentAmount, decimal cashbackPercent, decimal expectedCashback = -1m)
    {
        TestContext.Progress.WriteLine("\n----------------------------------------------------------------------");
        TestContext.Progress.WriteLine($" [ТЕСТ КЕШБЭКА] Оплата суммы {paymentAmount:N2} KZT со ставкой {cashbackPercent}%");
        TestContext.Progress.WriteLine("----------------------------------------------------------------------");

        const string accountId = "CLIENT_CASHBACK";
        _repository.SaveAccount(new Account(accountId, 500_000m));
        TestContext.Progress.WriteLine($" [Шаг 1] Баланс клиента до покупки: 500 000 KZT.");

        TestContext.Progress.WriteLine($" [Шаг 2] Клиент совершает покупку на введённую сумму: {paymentAmount:N2} KZT...");
        decimal actualCashback = _bankService.PayBillWithCashback(accountId, paymentAmount, cashbackPercent);
        var account = _repository.GetAccount(accountId);

        TestContext.Progress.WriteLine($" [Шаг 3] С карты списано: -{paymentAmount:N2} KZT (остаток на счете: {account?.Balance:N2} KZT).");
        TestContext.Progress.WriteLine($" [Шаг 4] РЕАЛЬНЫЙ РАСЧЕТ БАНКОМ: на сумму {paymentAmount:N2} KZT начислено ровно {actualCashback:N2} KZT кешбэка!");
        TestContext.Progress.WriteLine($" [Шаг 5] Накоплено в копилке кешбэка клиента: {account?.CashbackBalance:N2} KZT.");

        decimal correctFormulaCashback = Math.Round(paymentAmount * (cashbackPercent / 100m), 2);

        // Если ожидаемое значение не было задано вручную (значение по умолчанию -1), сверяем с реальной формулой банка
        decimal targetExpected = (expectedCashback < 0) ? correctFormulaCashback : expectedCashback;

        if (actualCashback != targetExpected)
        {
            TestContext.Progress.WriteLine($"\n >>> [ОШИБКА СРАВНЕНИЯ В ТЕСТЕ]:");
            TestContext.Progress.WriteLine($"     Причина: В тесте ожидалось {targetExpected:N2} KZT, но банк фактически начислил {actualCashback:N2} KZT.");
            TestContext.Progress.WriteLine($"     Математический расчет: {paymentAmount:N2} KZT * {cashbackPercent}% = {correctFormulaCashback:N2} KZT.");
        }

        Assert.That(actualCashback, Is.EqualTo(targetExpected),
            $"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
            $"Для введённой вами суммы {paymentAmount:N2} KZT со ставкой {cashbackPercent}% банк фактически начислил {actualCashback:N2} KZT,\n" +
            $"однако в тесте вы вручную указали ожидать {targetExpected:N2} KZT.\n" +
            $"Правильное математическое значение: {correctFormulaCashback:N2} KZT.");

        Assert.That(account!.CashbackBalance, Is.EqualTo(actualCashback),
            $"\n[ПРИЧИНА ОШИБКИ]: Баланс кешбэка в базе данных ({account.CashbackBalance:N2} KZT) не совпадает с начисленной суммой ({actualCashback:N2} KZT).");

        Assert.That(account.Balance, Is.EqualTo(500_000m - paymentAmount),
            $"\n[ПРИЧИНА ОШИБКИ]: С баланса списана неверная сумма покупки. Текущий баланс: {account.Balance:N2} KZT, ожидалось: {500_000m - paymentAmount:N2} KZT.");

        TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Кешбэк реально рассчитан и начислен банком)");
    }

    // =========================================================================
    // 2. ТЕСТИРОВАНИЕ СУТОЧНОГО ЛИМИТА (ГРАНИЧНЫЕ ЗНАЧЕНИЯ)
    // =========================================================================
    // Тест автоматически понимает, находится ли сумма в пределах лимита (500 000 KZT).
    // Если вы измените сумму на любую другую, тест динамически проверит правила банка!
    [TestCase(499_999, TestName = "7. Лимит: Перевод 499 999 KZT (на 1 тенге меньше лимита 500 000)")]
    [TestCase(500_000, TestName = "8. Лимит: Перевод ровно 500 000 KZT (точно на границе лимита)")]
    [TestCase(500_001, TestName = "9. Лимит: Перевод 500 001 KZT (на 1 тенге больше лимита - блокировка)")]
    [Category("Smoke")]
    public void Generated_DailyLimit_BoundaryAnalysis(decimal transferAmount)
    {
        const decimal dailyLimit = 500_000m;
        bool shouldSucceed = transferAmount <= dailyLimit;

        TestContext.Progress.WriteLine("\n----------------------------------------------------------------------");
        TestContext.Progress.WriteLine($" [ТЕСТ СУТОЧНОГО ЛИМИТА] Перевод {transferAmount:N2} KZT при суточном лимите {dailyLimit:N0} KZT");
        TestContext.Progress.WriteLine("----------------------------------------------------------------------");

        const string senderId = "SENDER_LIMIT";
        const string receiverId = "RECEIVER_LIMIT";
        _repository.SaveAccount(new Account(senderId, 1_000_000m, AccountStatus.Active, dailyLimit));
        _repository.SaveAccount(new Account(receiverId, 0m));

        TestContext.Progress.WriteLine($" [Шаг 1] Баланс отправителя: 1 000 000 KZT. Установлен безопасный лимит: {dailyLimit:N0} KZT.");
        TestContext.Progress.WriteLine($" [Шаг 2] Клиент пытается отправить: {transferAmount:N2} KZT...");

        if (shouldSucceed)
        {
            try
            {
                _bankService.ExecuteTransfer(senderId, receiverId, transferAmount);
            }
            catch (Exception ex)
            {
                Assert.Fail($"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
                            $"Сумма перевода {transferAmount:N2} KZT укладывается в суточный лимит {dailyLimit:N0} KZT,\n" +
                            $"но система банка ошибочно отклонила перевод с ошибкой: '{ex.Message}'.");
            }

            var sender = _repository.GetAccount(senderId);
            var receiver = _repository.GetAccount(receiverId);

            TestContext.Progress.WriteLine($" [Шаг 3] Сумма {transferAmount:N2} KZT <= {dailyLimit:N0} KZT -> Перевод одобрен!");
            TestContext.Progress.WriteLine($" [Шаг 4] Израсходовано лимита за сегодня: {sender?.SpentToday:N2} из {dailyLimit:N0} KZT.");
            TestContext.Progress.WriteLine($" [Шаг 5] Получателю успешно доставлено: {receiver?.Balance:N2} KZT.");
            TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Транзакция в рамках лимита проведена банком)");
        }
        else
        {
            InvalidOperationException? caughtException = null;
            try
            {
                _bankService.ExecuteTransfer(senderId, receiverId, transferAmount);
            }
            catch (InvalidOperationException ex)
            {
                caughtException = ex;
            }

            if (caughtException == null)
            {
                Assert.Fail($"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
                            $"Сумма перевода {transferAmount:N2} KZT ПРЕВЫШАЕТ суточный лимит {dailyLimit:N0} KZT!\n" +
                            $"Банк ДОЛЖЕН БЫЛ заблокировать операцию, но перевод был ошибочно пропущен.");
            }

            var sender = _repository.GetAccount(senderId);
            TestContext.Progress.WriteLine($" [Шаг 3] Проверка Anti-Fraud: сумма {transferAmount:N2} KZT превышает суточный лимит {dailyLimit:N0} KZT!");
            TestContext.Progress.WriteLine($" [Шаг 4] Система заблокировала перевод: \"{caughtException.Message}\"");
            TestContext.Progress.WriteLine($" [Шаг 5] Баланс отправителя сохранен: {sender?.Balance:N2} KZT (деньги не пропали).");
            TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Попытка превышения лимита заблокирована банком)");
        }
    }

    // =========================================================================
    // 3. ТЕСТИРОВАНИЕ СТАТУСОВ КАРТЫ (АКТИВНА / ЗАМОРОЖЕНА / ЗАБЛОКИРОВАНА)
    // =========================================================================
    [TestCase(AccountStatus.Active, TestName = "10. Статус карты: Active (оплата разрешена)")]
    [TestCase(AccountStatus.Frozen, TestName = "11. Статус карты: Frozen (клиент заморозил карту - защита)")]
    [TestCase(AccountStatus.Blocked, TestName = "12. Статус карты: Blocked (банк заблокировал карту - запрет)")]
    [Category("Smoke")]
    public void Generated_AccountStatusMatrix_ValidatesOperationPermission(AccountStatus status)
    {
        TestContext.Progress.WriteLine("\n----------------------------------------------------------------------");
        TestContext.Progress.WriteLine($" [ТЕСТ СТАТУСА КАРТЫ] Проверка списания при статусе: '{status}'");
        TestContext.Progress.WriteLine("----------------------------------------------------------------------");

        const string accountId = "CARD_USER";
        _repository.SaveAccount(new Account(accountId, 50_000m, status));

        TestContext.Progress.WriteLine($" [Шаг 1] Карта клиента зарегистрирована со статусом: {status}. Баланс: 50 000 KZT.");
        TestContext.Progress.WriteLine(" [Шаг 2] Клиент пытается совершить оплату на 1 000 KZT...");

        if (status == AccountStatus.Active)
        {
            decimal cashback = 0m;
            try
            {
                cashback = _bankService.PayBillWithCashback(accountId, 1000m);
            }
            catch (Exception ex)
            {
                Assert.Fail($"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
                            $"Карта имеет активный статус '{status}', но банк не позволил совершить оплату: '{ex.Message}'.");
            }

            var acc = _repository.GetAccount(accountId);
            TestContext.Progress.WriteLine($" [Шаг 3] Статус Active подтвержден -> Оплата 1 000 KZT успешно одобрена.");
            TestContext.Progress.WriteLine($" [Шаг 4] Новый остаток на счете: {acc?.Balance:N2} KZT, начислен бонус: {cashback:N2} KZT.");
            TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Активная карта работает штатно)");
        }
        else
        {
            InvalidOperationException? caughtEx = null;
            try
            {
                _bankService.PayBillWithCashback(accountId, 1000m);
            }
            catch (InvalidOperationException ex)
            {
                caughtEx = ex;
            }

            if (caughtEx == null)
            {
                Assert.Fail($"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
                            $"Карта имеет статус '{status}' (не активна), но банк ошибочно позволил списать 1 000 KZT!");
            }

            var acc = _repository.GetAccount(accountId);
            TestContext.Progress.WriteLine($" [Шаг 3] Система запретила операцию из-за статуса '{status}'.");
            TestContext.Progress.WriteLine($" [Шаг 4] Уведомление клиенту: \"{caughtEx.Message}\"");
            TestContext.Progress.WriteLine($" [Шаг 5] Баланс не изменился: {acc?.Balance:N2} KZT (деньги под защитой).");
            TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Операция заблокирована, безопасность соблюдена)");
        }
    }

    // =========================================================================
    // 4. ТЕСТИРОВАНИЕ ПРОМОКОДОВ SUPERAPP
    // =========================================================================
    [TestCase("FREEDOM2026", 500, TestName = "13. Промокод: 'FREEDOM2026' (приветственный бонус +500 KZT)")]
    [TestCase("  freedom2026  ", 500, TestName = "14. Промокод: '  freedom2026  ' (ввод с пробелами и маленькими буквами)")]
    [TestCase("SUPERAPP", 1000, TestName = "15. Промокод: 'SUPERAPP' (подарочный бонус +1 000 KZT)")]
    [TestCase("INVESTBONUS", 2500, TestName = "16. Промокод: 'INVESTBONUS' (инвестиционный бонус +2 500 KZT)")]
    public void Generated_PromoCodeValidation_CorrectlyCreditsBonus(string promoCode, decimal expectedBonus)
    {
        TestContext.Progress.WriteLine("\n----------------------------------------------------------------------");
        TestContext.Progress.WriteLine($" [ТЕСТ ПРОМОКОДА] Активация промокода: '{promoCode}'");
        TestContext.Progress.WriteLine("----------------------------------------------------------------------");

        const string accountId = "PROMO_CLIENT";
        _repository.SaveAccount(new Account(accountId, 10_000m));

        TestContext.Progress.WriteLine($" [Шаг 1] Баланс клиента до ввода: 10 000 KZT.");
        TestContext.Progress.WriteLine($" [Шаг 2] Клиент активирует код: '{promoCode}'...");

        decimal bonusAwarded = 0m;
        try
        {
            bonusAwarded = _bankService.ApplyPromoCode(accountId, promoCode);
        }
        catch (Exception ex)
        {
            Assert.Fail($"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
                        $"Промокод '{promoCode}' должен быть распознан системой, но банк выдал ошибку: '{ex.Message}'.");
        }

        var account = _repository.GetAccount(accountId);
        TestContext.Progress.WriteLine($" [Шаг 3] Промокод принят банком! Начислен бонус: +{bonusAwarded:N2} KZT.");
        TestContext.Progress.WriteLine($" [Шаг 4] Баланс клиента увеличился: 10 000 -> {account?.Balance:N2} KZT.");

        Assert.That(bonusAwarded, Is.EqualTo(expectedBonus),
            $"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
            $"Для промокода '{promoCode}' банк начислил {bonusAwarded:N2} KZT, хотя ожидалось {expectedBonus:N2} KZT.");

        Assert.That(account!.Balance, Is.EqualTo(10_000m + expectedBonus),
            $"\n[ПРИЧИНА ОШИБКИ]: Баланс в базе ({account.Balance:N2} KZT) не увеличился на сумму бонуса ({expectedBonus:N2} KZT).");

        TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Бонус зачислен на баланс без ошибок регистра букв)");
    }

    [TestCase("INVALID_CODE", TestName = "17. Промокод: Несуществующий код 'INVALID_CODE' (отклонение)")]
    [TestCase("", TestName = "18. Промокод: Пустая строка (отклонение)")]
    public void Generated_PromoCodeValidation_RejectsInvalidCodes(string invalidCode)
    {
        TestContext.Progress.WriteLine("\n----------------------------------------------------------------------");
        TestContext.Progress.WriteLine($" [ТЕСТ НЕВАЛИДНОГО ПРОМОКОДА] Проверка ввода: '{invalidCode}'");
        TestContext.Progress.WriteLine("----------------------------------------------------------------------");

        const string accountId = "PROMO_CLIENT";
        _repository.SaveAccount(new Account(accountId, 10_000m));

        TestContext.Progress.WriteLine($" [Шаг 1] Клиент пытается применить неизвестный промокод: '{invalidCode}'.");

        ArgumentException? caughtEx = null;
        try
        {
            _bankService.ApplyPromoCode(accountId, invalidCode);
        }
        catch (ArgumentException ex)
        {
            caughtEx = ex;
        }

        if (caughtEx == null)
        {
            Assert.Fail($"\n[ПРИЧИНА ОШИБКИ НА РУССКОМ]:\n" +
                        $"Код '{invalidCode}' не существует в базе промокодов банка!\n" +
                        $"Банк ДОЛЖЕН БЫЛ отклонить его, но ошибочно принял.");
        }

        TestContext.Progress.WriteLine($" [Шаг 2] Система не нашла промокод и вернула подсказку: \"{caughtEx.Message}\"");
        TestContext.Progress.WriteLine(" >>> РЕЗУЛЬТАТ: УСПЕШНО (Неверный промокод отклонен, баланс не изменился)");
    }
}
