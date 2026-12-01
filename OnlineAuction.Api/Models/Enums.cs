namespace OnlineAuction.Api.Models;

public enum LotCategory { Antiques, Art, RareCollectibles, Coins, Jewelry, Other }

public enum LotStatus { Draft, Active, Unsold, AwaitingPayment }

public enum BidStatus { Leading, Outbid, Won, Lost }

public enum DepositStatus { Held, Released, Applied }
