using System;
using System.Diagnostics;
using System.Security;
using System.Threading.Tasks;
using NUnit.Framework;
using FreedomBank;

namespace FreedomBank.Tests;

[TestFixture]
[Category("Regression")] // ЛР13: весь набор — полный регрессионный прогон
public class FreedomBankDynamicSystemTests
{
    private AccountRepository _repository = null!;
    private FreedomBankService _bankService = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new AccountRepository();
        _bankService = new FreedomBankService(_repository);
    }

    [Test]
    [Category("Smoke")]
    public void System_01_Functional_CompleteUserBankingWorkflow()
    {
        const string senderId = "FUNC_SENDER";
        const string receiverId = "FUNC_RECEIVER";
        _repository.SaveAccount(new Account(senderId, 5000m));
        _repository.SaveAccount(new Account(receiverId, 1000m));

        bool isAuthenticated = _bankService.AuthenticateUser(senderId, "1234");
        Assert.That(isAuthenticated, Is.True);

        _bankService.ConvertAndDepositFreedom(senderId, 50m);
        var senderAfterBonus = _repository.GetAccount(senderId);
        Assert.That(senderAfterBonus!.Balance, Is.EqualTo(5369m));

        _bankService.ExecuteTransfer(senderId, receiverId, 2000m);
        var senderFinal = _repository.GetAccount(senderId);
        var receiverFinal = _repository.GetAccount(receiverId);

        Assert.That(senderFinal!.Balance, Is.EqualTo(3369m));
        Assert.That(receiverFinal!.Balance, Is.EqualTo(3000m));
    }

    [Test]
    public void System_02_Performance_HighThroughputBatchTransfers_ExecutionSpeed()
    {
        const string senderId = "PERF_SENDER";
        const string receiverId = "PERF_RECEIVER";
        _repository.SaveAccount(new Account(senderId, 1_000_000m));
        _repository.SaveAccount(new Account(receiverId, 0m));

        const int operationsCount = 1000;
        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < operationsCount; i++)
        {
            _bankService.ExecuteTransfer(senderId, receiverId, 1m);
        }
        stopwatch.Stop();

        Assert.That(stopwatch.Elapsed.TotalMilliseconds, Is.LessThan(1000));
    }

    [Test]
    public void System_03_Stress_ConcurrentTransfers_RaceConditionResistance()
    {
        const string senderId = "STRESS_SENDER";
        const string receiverId = "STRESS_RECEIVER";
        _repository.SaveAccount(new Account(senderId, 1000m));
        _repository.SaveAccount(new Account(receiverId, 0m));

        Parallel.For(0, 100, _ =>
        {
            _bankService.ExecuteTransfer(senderId, receiverId, 10m);
        });

        var sender = _repository.GetAccount(senderId);
        var receiver = _repository.GetAccount(receiverId);

        Assert.That(sender, Is.Not.Null);
        Assert.That(receiver, Is.Not.Null);
        Assert.That(sender!.Balance, Is.EqualTo(0m));
        Assert.That(receiver!.Balance, Is.EqualTo(1000m));
    }

    [Test]
    public void System_04_Configuration_MultiRegionFeePolicies()
    {
        const string senderId = "CONF_SENDER";
        const string receiverId = "CONF_RECEIVER";
        _repository.SaveAccount(new Account(senderId, 5000m));
        _repository.SaveAccount(new Account(receiverId, 0m));

        _bankService.SystemRegion = "KZT";
        _bankService.ExecuteTransfer(senderId, receiverId, 1000m);
        var senderKzt = _repository.GetAccount(senderId);
        Assert.That(senderKzt!.Balance, Is.EqualTo(4000m));

        _bankService.SystemRegion = "UK";
        _bankService.ExecuteTransfer(senderId, receiverId, 1000m);
        var senderUk = _repository.GetAccount(senderId);
        Assert.That(senderUk!.Balance, Is.EqualTo(2980m));
    }

    [Test]
    [Category("Smoke")]
    public void System_05_Security_BruteForceProtection_LocksAccount()
    {
        const string accountId = "SEC_CLIENT_99";

        Assert.That(_bankService.AuthenticateUser(accountId, "0000"), Is.False);
        Assert.That(_bankService.AuthenticateUser(accountId, "1111"), Is.False);
        Assert.That(_bankService.AuthenticateUser(accountId, "8888"), Is.False);

        var secEx = Assert.Throws<SecurityException>(() =>
        {
            _bankService.AuthenticateUser(accountId, "1234");
        });

        Assert.That(secEx, Is.Not.Null);
        Assert.That(secEx!.Message, Does.Contain("Account Locked"));
    }

    [Test]
    public void System_06_Reliability_RollbackOnFailure_MaintainsDataConsistency()
    {
        const string senderId = "RELIABLE_SENDER";
        const string receiverId = "RELIABLE_RECEIVER";
        _repository.SaveAccount(new Account(senderId, 2500m));
        _repository.SaveAccount(new Account(receiverId, 500m));

        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            _bankService.ExecuteTransfer(senderId, receiverId, 5000m);
        });

        var senderAfterCrash = _repository.GetAccount(senderId);
        var receiverAfterCrash = _repository.GetAccount(receiverId);

        Assert.That(senderAfterCrash, Is.Not.Null);
        Assert.That(receiverAfterCrash, Is.Not.Null);
        Assert.That(senderAfterCrash!.Balance, Is.EqualTo(2500m));
        Assert.That(receiverAfterCrash!.Balance, Is.EqualTo(500m));
    }

    [Test]
    public void System_07_Usability_UserFriendlyValidationAndClearErrorMessages()
    {
        const string senderId = "UX_CLIENT";
        _repository.SaveAccount(new Account(senderId, 3000m));

        var exNegative = Assert.Throws<ArgumentException>(() =>
        {
            _bankService.ExecuteTransfer(senderId, "ANY_RECEIVER", -100m);
        });
        Assert.That(exNegative!.Message, Does.Contain("Сумма перевода должна быть больше нуля"));

        var exEmpty = Assert.Throws<ArgumentException>(() =>
        {
            _bankService.ExecuteTransfer("", "ANY_RECEIVER", 500m);
        });
        Assert.That(exEmpty!.Message, Does.Contain("Идентификатор отправителя не может быть пустым"));

        var exSelf = Assert.Throws<ArgumentException>(() =>
        {
            _bankService.ExecuteTransfer(senderId, senderId, 500m);
        });
        Assert.That(exSelf!.Message, Does.Contain("Счета отправителя и получателя не могут совпадать"));
    }
}
