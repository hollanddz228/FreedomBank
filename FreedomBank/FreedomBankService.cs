using System;
using System.Collections.Generic;
using System.Security;

namespace FreedomBank;

public class FreedomBankService
{
    private const decimal FreedomCoinRate = 7.38m;
    private readonly AccountRepository _repository;
    private readonly object _transferLock = new();
    private readonly Dictionary<string, int> _failedLogins = new();

    public string SystemRegion { get; set; } = "KZT";

    public FreedomBankService(AccountRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public bool AuthenticateUser(string accountId, string pin)
    {
        if (string.IsNullOrWhiteSpace(accountId))
            throw new ArgumentException("Идентификатор аккаунта не может быть пустым.", nameof(accountId));

        lock (_failedLogins)
        {
            if (_failedLogins.TryGetValue(accountId, out int attempts) && attempts >= 3)
            {
                throw new SecurityException("Account Locked");
            }

            if (pin != "1234")
            {
                _failedLogins[accountId] = attempts + 1;
                return false;
            }

            _failedLogins[accountId] = 0;
            return true;
        }
    }

    public void FreezeAccount(string accountId)
    {
        var account = _repository.GetAccount(accountId)
            ?? throw new InvalidOperationException($"Счет {accountId} не найден.");

        _repository.UpdateStatus(accountId, AccountStatus.Frozen);
    }

    public void UnfreezeAccount(string accountId)
    {
        var account = _repository.GetAccount(accountId)
            ?? throw new InvalidOperationException($"Счет {accountId} не найден.");

        _repository.UpdateStatus(accountId, AccountStatus.Active);
    }

    public void BlockAccount(string accountId)
    {
        var account = _repository.GetAccount(accountId)
            ?? throw new InvalidOperationException($"Счет {accountId} не найден.");

        _repository.UpdateStatus(accountId, AccountStatus.Blocked);
    }

    public decimal PayBillWithCashback(string accountId, decimal amount, decimal cashbackPercent = 2.0m)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма платежа должна быть больше нуля.", nameof(amount));

        if (cashbackPercent < 0 || cashbackPercent > 50)
            throw new ArgumentException("Процент кешбэка должен быть в диапазоне от 0% до 50%.", nameof(cashbackPercent));

        lock (_transferLock)
        {
            var account = _repository.GetAccount(accountId)
                ?? throw new InvalidOperationException($"Счет {accountId} не найден.");

            if (account.Status == AccountStatus.Frozen)
                throw new InvalidOperationException("Операция отклонена: счет временно заморожен клиентом.");

            if (account.Status == AccountStatus.Blocked)
                throw new InvalidOperationException("Операция отклонена: счет заблокирован службой безопасности банка.");

            if (account.Balance < amount)
                throw new InvalidOperationException($"Недостаточно средств. Баланс: {account.Balance}, требуется: {amount}");

            if (account.SpentToday + amount > account.DailyLimit)
                throw new InvalidOperationException($"Превышен суточный лимит операций ({account.DailyLimit} KZT). Доступный остаток лимита: {account.DailyLimit - account.SpentToday} KZT.");

            _repository.UpdateBalance(accountId, account.Balance - amount);
            _repository.AddSpentToday(accountId, amount);

            decimal cashback = Math.Round(amount * (cashbackPercent / 100m), 2);
            if (cashback > 0)
            {
                _repository.AddCashback(accountId, cashback);
            }

            return cashback;
        }
    }

    public decimal ApplyPromoCode(string accountId, string promoCode)
    {
        if (string.IsNullOrWhiteSpace(promoCode))
            throw new ArgumentException("Промокод не может быть пустым.", nameof(promoCode));

        lock (_transferLock)
        {
            var account = _repository.GetAccount(accountId)
                ?? throw new InvalidOperationException($"Счет {accountId} не найден.");

            if (account.Status != AccountStatus.Active)
                throw new InvalidOperationException("Активация промокода доступна только для активных счетов.");

            decimal bonus = promoCode.Trim().ToUpperInvariant() switch
            {
                "FREEDOM2026" => 500m,
                "SUPERAPP" => 1000m,
                "INVESTBONUS" => 2500m,
                _ => throw new ArgumentException($"Недействительный промокод: '{promoCode}'.")
            };

            _repository.UpdateBalance(accountId, account.Balance + bonus);
            return bonus;
        }
    }

    public void ExecuteTransfer(string senderId, string receiverId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма перевода должна быть больше нуля.", nameof(amount));

        if (string.IsNullOrWhiteSpace(senderId))
            throw new ArgumentException("Идентификатор отправителя не может быть пустым.", nameof(senderId));

        if (string.IsNullOrWhiteSpace(receiverId))
            throw new ArgumentException("Идентификатор получателя не может быть пустым.", nameof(receiverId));

        if (senderId == receiverId)
            throw new ArgumentException("Счета отправителя и получателя не могут совпадать.");

        lock (_transferLock)
        {
            var sender = _repository.GetAccount(senderId)
                ?? throw new InvalidOperationException($"Счет отправителя {senderId} не найден.");

            var receiver = _repository.GetAccount(receiverId)
                ?? throw new InvalidOperationException($"Счет получателя {receiverId} не найден.");

            if (sender.Status == AccountStatus.Frozen)
                throw new InvalidOperationException("Перевод невозможен: счет отправителя заморожен.");

            if (sender.Status == AccountStatus.Blocked)
                throw new InvalidOperationException("Перевод невозможен: счет отправителя заблокирован.");

            if (receiver.Status == AccountStatus.Blocked)
                throw new InvalidOperationException("Перевод невозможен: счет получателя заблокирован.");

            decimal fee = SystemRegion == "UK" ? amount * 0.02m : 0m;
            decimal totalDeduction = amount + fee;

            if (sender.Balance < totalDeduction)
                throw new InvalidOperationException($"Недостаточно средств на счете отправителя {senderId}. Баланс: {sender.Balance}, требуется: {totalDeduction}");

            if (sender.SpentToday + totalDeduction >= sender.DailyLimit)
                throw new InvalidOperationException($"Превышен суточный лимит операций ({sender.DailyLimit} KZT). Доступный остаток: {sender.DailyLimit - sender.SpentToday} KZT.");

            _repository.UpdateBalance(senderId, sender.Balance - totalDeduction);
            _repository.AddSpentToday(senderId, totalDeduction);
            _repository.UpdateBalance(receiverId, receiver.Balance + amount);
        }
    }

    public void ConvertAndDepositFreedom(string accountId, decimal freedomCoins)
    {
        if (freedomCoins <= 0)
            throw new ArgumentException("Количество Freedom Coins должно быть больше нуля.", nameof(freedomCoins));

        if (string.IsNullOrWhiteSpace(accountId))
            throw new ArgumentException("Идентификатор счета не может быть пустым.", nameof(accountId));

        var account = _repository.GetAccount(accountId)
            ?? throw new InvalidOperationException($"Счет {accountId} не найден.");

        decimal amountKzt = freedomCoins * FreedomCoinRate;
        _repository.UpdateBalance(accountId, account.Balance + amountKzt);
    }
}
