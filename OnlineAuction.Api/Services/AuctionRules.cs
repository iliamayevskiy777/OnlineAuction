namespace OnlineAuction.Api.Services;

public static class AuctionRules
{
    public const decimal MinBidStepRatio = 0.05m;   // крок >= 5% від стартової ціни
    public const decimal CommissionRate = 0.07m;    // комісія платформи 7% від ціни молотка
    public const decimal DepositRate = 0.10m;       // гарантійний депозит 10% від ставки (імітація)
    public const int MinDurationDays = 1;
    public const int MaxDurationDays = 14;
    public static readonly TimeSpan SoftCloseWindow = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan SoftCloseExtension = TimeSpan.FromMinutes(3);
}

/// <summary>Єдиний замок для операцій, що змінюють лоти/ставки (захист від гонки ставок).</summary>
public static class AuctionSync
{
    public static readonly object Root = new();
}
