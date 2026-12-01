using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OnlineAuction.Api.Models;

/// <summary>Ставка покупця. Зв'язок: AuctionLot 1 — * Bid (через LotId).</summary>
public class Bid : IEntity
{
    [BsonId]
    public int Id { get; set; }

    public int LotId { get; set; }
    public string BidderName { get; set; } = string.Empty;
    public string BidderEmail { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Amount { get; set; }

    /// <summary>Гарантійний депозит, заблокований під цю ставку.</summary>
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal DepositAmount { get; set; }

    [BsonRepresentation(BsonType.String)]
    public DepositStatus DepositStatus { get; set; }

    [BsonRepresentation(BsonType.String)]
    public BidStatus Status { get; set; }

    public DateTime PlacedAt { get; set; }
}