using OnlineAuction.Api.Models;

namespace OnlineAuction.Api.Dtos;

/// <summary>DTO для створення / оновлення продавця.</summary>
public class SellerRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsVerified { get; set; }
}

/// <summary>DTO відповіді з даними продавця.</summary>
public class SellerResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsVerified { get; set; }
    public DateTime RegisteredAt { get; set; }
}

/// <summary>Тіло запиту для створення/оновлення лота (чернетка).</summary>
public class AuctionLotRequest
{
    public int SellerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public LotCategory Category { get; set; }
    public decimal StartingPrice { get; set; }
    public decimal BidStep { get; set; }
    public decimal? ReservePrice { get; set; }
}

/// <summary>DTO відповіді з даними лота аукціону.</summary>
public class AuctionLotResponseDto
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public LotCategory Category { get; set; }
    public LotStatus Status { get; set; }
    public decimal StartingPrice { get; set; }
    public decimal BidStep { get; set; }
    public decimal? ReservePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public int? CurrentBidId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? FinalPrice { get; set; }
    public decimal? PlatformCommission { get; set; }
    public decimal? TotalToPay { get; set; }
    public string? WinnerEmail { get; set; }
    public DateTime? InvoiceIssuedAt { get; set; }
}

/// <summary>Бізнес-задача 1: відкриття торгів.</summary>
public class PublishLotRequest
{
    /// <summary>Тривалість аукціону в добах (1–14).</summary>
    public int DurationDays { get; set; }
}

/// <summary>Бізнес-задача 2: нова ставка.</summary>
public class BidRequest
{
    public string BidderName { get; set; } = string.Empty;
    public string BidderEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

/// <summary>DTO відповіді зі ставкою.</summary>
public class BidResponseDto
{
    public int Id { get; set; }
    public int LotId { get; set; }
    public string BidderName { get; set; } = string.Empty;
    public string BidderEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal DepositAmount { get; set; }
    public DepositStatus DepositStatus { get; set; }
    public BidStatus Status { get; set; }
    public DateTime PlacedAt { get; set; }
}

public class BidContactUpdateRequest
{
    public string BidderName { get; set; } = string.Empty;
    public string BidderEmail { get; set; } = string.Empty;
}

public record PlaceBidResult(
    Bid Bid,
    decimal CurrentPrice,
    DateTime EndTime,
    bool SoftCloseApplied,
    int? OutbidBidId);

public record InvoiceDto(
    int LotId,
    string LotTitle,
    string WinnerEmail,
    decimal HammerPrice,
    decimal CommissionRate,
    decimal PlatformCommission,
    decimal TotalToPay,
    DateTime IssuedAt);

public record CloseLotResult(AuctionLot Lot, InvoiceDto? Invoice);
