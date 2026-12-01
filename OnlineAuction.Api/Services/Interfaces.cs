using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;

namespace OnlineAuction.Api.Services;

public interface ISellerService
{
    Task<IReadOnlyList<Seller>> GetAllAsync();
    Task<Seller> GetAsync(int id);
    Task<Seller> CreateAsync(Seller seller);
    Task<Seller> UpdateAsync(int id, Seller seller);
    Task DeleteAsync(int id);
}

public record AuctionLotStatistics(
    int TotalLots,
    int ActiveLots,
    int DraftLots,
    int AwaitingPaymentLots,
    decimal TotalStartingVolume,
    decimal AverageStartingPrice,
    decimal MaxStartingPrice,
    decimal MinStartingPrice
);

public interface IAuctionLotService
{
    Task<IReadOnlyList<AuctionLot>> GetAllAsync(LotStatus? status, LotCategory? category, int? sellerId);
    Task<IReadOnlyList<AuctionLot>> GetBySellerAsync(int sellerId);
    Task<AuctionLot> GetAsync(int id);
    Task<AuctionLot> CreateAsync(AuctionLotRequest request);
    Task<AuctionLot> UpdateAsync(int id, AuctionLotRequest request);
    Task DeleteAsync(int id);

    // Нові методи агрегації та обчислень над колекціями за допомогою LINQ (ЛР5 Завдання 2)
    Task<AuctionLotStatistics> GetStatisticsAsync();
    Task<IReadOnlyList<AuctionLot>> GetTopExpensiveLotsAsync(int count);
    Task<decimal> CalculateTotalStartingPriceBySellerAsync(int sellerId);
}

public interface IBidService
{
    Task<IReadOnlyList<Bid>> GetAllAsync(int? lotId);
    Task<IReadOnlyList<Bid>> GetByLotAsync(int lotId);
    Task<Bid> GetAsync(int id);
    Task<Bid> UpdateContactAsync(int id, BidContactUpdateRequest request);
    Task DeleteAsync(int id);
}

/// <summary>Три бізнес-задачі варіанта 18.</summary>
public interface IAuctionService
{
    /// <summary>Задача 1: публікація лота та відкриття торгів.</summary>
    Task<AuctionLot> PublishAsync(int lotId, PublishLotRequest request);

    /// <summary>Задача 2: прийом ставки + Soft Close.</summary>
    Task<PlaceBidResult> PlaceBidAsync(int lotId, BidRequest request);

    /// <summary>Задача 3: закриття торгів, переможець, інвойс.</summary>
    Task<CloseLotResult> CloseLotAsync(int lotId);
    Task<int> CloseExpiredLotsAsync();
    Task<InvoiceDto> GetInvoiceAsync(int lotId);

    /// <summary>Лише для тестування (Development): зсув часу завершення.</summary>
    Task<AuctionLot> DevSetEndTimeAsync(int lotId, int minutesFromNow);
}
