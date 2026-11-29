using System;
using NUnit.Framework;
using FreedomBank;

namespace FreedomBank.Tests;

/// <summary>
/// Лабораторная работа №13 — Регрессионное тестирование и непрерывная интеграция.
///
/// Набор делится на две категории:
///   • Smoke      — быстрый минимальный набор проверок основной функциональности
///                  (запускается первым в конвейере CI: dotnet test --filter "Category=Smoke");
///   • Regression — полный регрессионный набор (все тесты проекта).
///
/// Этот класс содержит дополнительные smoke-проверки ключевых операций банка;
/// часть smoke-тестов отмечена атрибутом [Category("Smoke")] в существующих классах.
/// </summary>
[TestFixture]
[Category("Regression")]
public class FreedomBankSmokeTests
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
    // SMOKE: базовые операции, без которых приложение считается неработоспособным
    // =========================================================================

    [Test]
    [Category("Smoke")]
    public void Smoke_Authenticate_CorrectPin_ReturnsTrue()
    {
        Assert.That(_bankService.AuthenticateUser("SMOKE_USER", "1234"), Is.True);
    }

    [Test]
    [Category("Smoke")]
    public void Smoke_Transfer_BasicTransfer_MovesMoneyBetweenAccounts()
    {
        _repository.SaveAccount(new Account("S_FROM", 10_000m));
        _repository.SaveAccount(new Account("S_TO", 0m));

        _bankService.ExecuteTransfer("S_FROM", "S_TO", 2_500m);

        Assert.Multiple(() =>
        {
            Assert.That(_repository.GetAccount("S_FROM")!.Balance, Is.EqualTo(7_500m));
            Assert.That(_repository.GetAccount("S_TO")!.Balance, Is.EqualTo(2_500m));
        });
    }

    [Test]
    [Category("Smoke")]
    public void Smoke_PayBill_ActiveAccount_DebitsBalanceAndCreditsCashback()
    {
        _repository.SaveAccount(new Account("S_PAY", 10_000m));

        decimal cashback = _bankService.PayBillWithCashback("S_PAY", 1_000m, 2m);

        Assert.Multiple(() =>
        {
            Assert.That(cashback, Is.EqualTo(20m));
            Assert.That(_repository.GetAccount("S_PAY")!.Balance, Is.EqualTo(9_000m));
        });
    }

    [Test]
    [Category("Smoke")]
    public void Smoke_PayBill_FrozenAccount_IsRejected()
    {
        _repository.SaveAccount(new Account("S_FROZEN", 10_000m, AccountStatus.Frozen));

        Assert.Throws<InvalidOperationException>(() =>
            _bankService.PayBillWithCashback("S_FROZEN", 1_000m));
    }
}
