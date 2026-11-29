namespace FreedomBank;

public enum AccountStatus
{
    Active,
    Frozen,  // Заморожен клиентом в приложении
    Blocked  // Заблокирован банком (финмониторинг / комплаенс)
}

public class Account
{
    public string AccountId { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public decimal DailyLimit { get; set; } = 500_000m; // Суточный лимит по умолчанию 500 000 KZT
    public decimal SpentToday { get; set; } = 0m;
    public decimal CashbackBalance { get; set; } = 0m;

    public Account()
    {
    }

    public Account(string accountId, decimal balance, AccountStatus status = AccountStatus.Active, decimal dailyLimit = 500_000m)
    {
        AccountId = accountId;
        Balance = balance;
        Status = status;
        DailyLimit = dailyLimit;
        SpentToday = 0m;
        CashbackBalance = 0m;
    }
}
