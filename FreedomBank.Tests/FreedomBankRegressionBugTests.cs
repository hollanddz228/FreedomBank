using System;
using NUnit.Framework;
using FreedomBank;

namespace FreedomBank.Tests;

/// <summary>
/// ЛР13. Тесты, воспроизводящие регрессию REG-001, найденную конвейером CI.
///
/// Суть регрессии: при «рефакторинге» проверки суточного лимита в
/// FreedomBankService.ExecuteTransfer оператор «&gt;» был заменен на «&gt;=».
/// В результате перевод на сумму, РАВНУЮ остатку суточного лимита, стал
/// отклоняться. Сбой обнаружил существующий тест
/// "8. Лимит: Перевод ровно 500 000 KZT (точно на границе лимита)".
///
/// Тесты ниже закрепляют исправление и дополнительно покрывают сценарии,
/// которых раньше не было в наборе: накопленный расход лимита несколькими
/// операциями, отсутствие побочных эффектов при отказе, комиссия региона UK.
/// </summary>
[TestFixture]
[Category("Regression")]
public class FreedomBankRegressionBugTests
{
    private const decimal DailyLimit = 500_000m;

    private AccountRepository _repository = null!;
    private FreedomBankService _bankService = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new AccountRepository();
        _bankService = new FreedomBankService(_repository);
    }

    // =========================================================================
    // REG-001: регрессия в проверке суточного лимита (найдена конвейером CI)
    // =========================================================================

    [Test]
    [Category("Smoke")]
    public void REG001_Transfer_ExactlyRemainingDailyLimit_AfterPreviousTransfers_IsAllowed()
    {
        // Сценарий, который НЕ покрывался ранее: лимит исчерпывается не одним,
        // а несколькими переводами (накопленный SpentToday + новый перевод == лимит).
        _repository.SaveAccount(new Account("R_FROM", 1_000_000m, AccountStatus.Active, DailyLimit));
        _repository.SaveAccount(new Account("R_TO", 0m));

        _bankService.ExecuteTransfer("R_FROM", "R_TO", 300_000m);

        Assert.DoesNotThrow(() => _bankService.ExecuteTransfer("R_FROM", "R_TO", 200_000m),
            "Перевод на сумму, равную остатку суточного лимита, должен быть разрешен (граница включительно).");

        var sender = _repository.GetAccount("R_FROM")!;
        Assert.Multiple(() =>
        {
            Assert.That(sender.SpentToday, Is.EqualTo(DailyLimit));
            Assert.That(sender.Balance, Is.EqualTo(500_000m));
            Assert.That(_repository.GetAccount("R_TO")!.Balance, Is.EqualTo(500_000m));
        });
    }

    [Test]
    public void REG001_Transfer_OneTengeOverRemainingDailyLimit_IsRejectedWithoutSideEffects()
    {
        _repository.SaveAccount(new Account("R_FROM", 1_000_000m, AccountStatus.Active, DailyLimit));
        _repository.SaveAccount(new Account("R_TO", 0m));
        _bankService.ExecuteTransfer("R_FROM", "R_TO", 300_000m);

        Assert.Throws<InvalidOperationException>(() =>
            _bankService.ExecuteTransfer("R_FROM", "R_TO", 200_001m));

        var sender = _repository.GetAccount("R_FROM")!;
        Assert.Multiple(() =>
        {
            Assert.That(sender.SpentToday, Is.EqualTo(300_000m), "Отклоненный перевод не должен расходовать лимит.");
            Assert.That(sender.Balance, Is.EqualTo(700_000m), "Отклоненный перевод не должен списывать деньги.");
        });
    }

    [Test]
    public void REG001_PayBill_ExactlyRemainingDailyLimit_IsAllowed()
    {
        // Та же граница проверяется и во втором месте кода — оплате счетов.
        _repository.SaveAccount(new Account("R_PAY", 1_000_000m, AccountStatus.Active, DailyLimit));
        _bankService.PayBillWithCashback("R_PAY", 450_000m, 0m);

        Assert.DoesNotThrow(() => _bankService.PayBillWithCashback("R_PAY", 50_000m, 0m));
        Assert.That(_repository.GetAccount("R_PAY")!.SpentToday, Is.EqualTo(DailyLimit));
    }

    [Test]
    public void REG001_Transfer_UkRegion_AmountPlusFeeExactlyAtLimit_IsAllowed()
    {
        // В регионе UK комиссия 2% входит в списание и в расход лимита:
        // 490 000 + 9 800 (2%) = 499 800; лимит 499 800 — ровно на границе.
        _bankService.SystemRegion = "UK";
        _repository.SaveAccount(new Account("UK_FROM", 1_000_000m, AccountStatus.Active, 499_800m));
        _repository.SaveAccount(new Account("UK_TO", 0m));

        Assert.DoesNotThrow(() => _bankService.ExecuteTransfer("UK_FROM", "UK_TO", 490_000m));
        Assert.That(_repository.GetAccount("UK_FROM")!.SpentToday, Is.EqualTo(499_800m));
    }
}
