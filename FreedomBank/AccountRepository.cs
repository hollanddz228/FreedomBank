using System;
using System.Collections.Generic;

namespace FreedomBank;

public class AccountRepository
{
    private readonly Dictionary<string, Account> _accounts = new();
    private readonly object _repoLock = new();

    public void SaveAccount(Account account)
    {
        if (account == null)
            throw new ArgumentNullException(nameof(account));

        lock (_repoLock)
        {
            _accounts[account.AccountId] = new Account(account.AccountId, account.Balance, account.Status, account.DailyLimit)
            {
                SpentToday = account.SpentToday,
                CashbackBalance = account.CashbackBalance
            };
        }
    }

    public IReadOnlyCollection<Account> GetAllAccounts()
    {
        lock (_repoLock)
        {
            var list = new List<Account>();
            foreach (var account in _accounts.Values)
            {
                list.Add(new Account(account.AccountId, account.Balance, account.Status, account.DailyLimit)
                {
                    SpentToday = account.SpentToday,
                    CashbackBalance = account.CashbackBalance
                });
            }
            return list;
        }
    }

    public Account? GetAccount(string accountId)
    {
        lock (_repoLock)
        {
            if (_accounts.TryGetValue(accountId, out var account))
            {
                return new Account(account.AccountId, account.Balance, account.Status, account.DailyLimit)
                {
                    SpentToday = account.SpentToday,
                    CashbackBalance = account.CashbackBalance
                };
            }

            return null;
        }
    }

    public void UpdateBalance(string accountId, decimal newBalance)
    {
        lock (_repoLock)
        {
            if (!_accounts.ContainsKey(accountId))
                throw new KeyNotFoundException($"Счет с идентификатором {accountId} не найден.");

            _accounts[accountId].Balance = newBalance;
        }
    }

    public void UpdateStatus(string accountId, AccountStatus newStatus)
    {
        lock (_repoLock)
        {
            if (!_accounts.ContainsKey(accountId))
                throw new KeyNotFoundException($"Счет с идентификатором {accountId} не найден.");

            _accounts[accountId].Status = newStatus;
        }
    }

    public void UpdateDailyLimit(string accountId, decimal newDailyLimit)
    {
        if (newDailyLimit < 0)
            throw new ArgumentException("Суточный лимит не может быть отрицательным.", nameof(newDailyLimit));

        lock (_repoLock)
        {
            if (!_accounts.ContainsKey(accountId))
                throw new KeyNotFoundException($"Счет с идентификатором {accountId} не найден.");

            _accounts[accountId].DailyLimit = newDailyLimit;
        }
    }

    public void AddSpentToday(string accountId, decimal amount)
    {
        lock (_repoLock)
        {
            if (!_accounts.ContainsKey(accountId))
                throw new KeyNotFoundException($"Счет с идентификатором {accountId} не найден.");

            _accounts[accountId].SpentToday += amount;
        }
    }

    public void AddCashback(string accountId, decimal cashbackAmount)
    {
        lock (_repoLock)
        {
            if (!_accounts.ContainsKey(accountId))
                throw new KeyNotFoundException($"Счет с идентификатором {accountId} не найден.");

            _accounts[accountId].CashbackBalance += cashbackAmount;
        }
    }
}
