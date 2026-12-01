using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OnlineAuction.Api.Models;

/// <summary>Лот аукціону. Зв'язок: Seller 1 — * AuctionLot (через SellerId).</summary>
public class AuctionLot : IEntity
{
    [BsonId]
    public int Id { get; set; }

    public int SellerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    [BsonRepresentation(BsonType.String)]
    public LotCategory Category { get; set; }

    [BsonRepresentation(BsonType.String)]
    public LotStatus Status { get; set; } = LotStatus.Draft;

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal StartingPrice { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal BidStep { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? ReservePrice { get; set; }

    /// <summary>Поточна найвища пропозиція (на старті = StartingPrice).</summary>
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal CurrentPrice { get; set; }

    public int? CurrentBidId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    // Дані угоди (заповнюються при закритті торгів)
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? FinalPrice { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? PlatformCommission { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal? TotalToPay { get; set; }

    public string? WinnerEmail { get; set; }
    public DateTime? InvoiceIssuedAt { get; set; }
}