using AutoMapper;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Storage;

namespace OnlineAuction.Api.Services;

public class AuctionLotService(
    IRepository<AuctionLot> lots,
    IRepository<Seller> sellers,
    IRepository<Bid> bids,
    IMapper mapper) : IAuctionLotService
{
    public async Task<IReadOnlyList<AuctionLot>> GetAllAsync(LotStatus? status, LotCategory? category, int? sellerId)
    {
        var all = await lots.GetAllAsync();
        return all
            .Where(l => status is null || l.Status == status)
            .Where(l => category is null || l.Category == category)
            .Where(l => sellerId is null || l.SellerId == sellerId)
            .ToList();
    }

    public async Task<IReadOnlyList<AuctionLot>> GetBySellerAsync(int sellerId)
    {
        if (await sellers.GetByIdAsync(sellerId) is null)
            throw AuctionException.NotFound("Продавця", sellerId);
        var all = await lots.GetAllAsync();
        return all.Where(l => l.SellerId == sellerId).ToList();
    }

    public async Task<AuctionLot> GetAsync(int id) =>
        await lots.GetByIdAsync(id) ?? throw AuctionException.NotFound("Лот", id);

    public async Task<AuctionLot> CreateAsync(AuctionLotRequest request)
    {
        if (await sellers.GetByIdAsync(request.SellerId) is null)
            throw AuctionException.NotFound("Продавця", request.SellerId);

        var lot = mapper.Map<AuctionLot>(request);
        lot.CreatedAt = DateTime.UtcNow;
        lot.Status = LotStatus.Draft;
        lot.CurrentPrice = request.StartingPrice;

        return await lots.AddAsync(lot);
    }

    public async Task<AuctionLot> UpdateAsync(int id, AuctionLotRequest request)
    {
        var lot = await GetAsync(id);
        if (lot.Status != LotStatus.Draft)
            throw AuctionException.Conflict("Редагувати можна лише лот у статусі Draft.");
        if (await sellers.GetByIdAsync(request.SellerId) is null)
            throw AuctionException.NotFound("Продавця", request.SellerId);

        mapper.Map(request, lot);
        await lots.UpdateAsync(lot);
        return lot;
    }

    public async Task DeleteAsync(int id)
    {
        var lot = await GetAsync(id);
        if (lot.Status is LotStatus.Active or LotStatus.AwaitingPayment)
            throw AuctionException.Conflict("Не можна видалити лот зі статусом Active або AwaitingPayment.");

        var allBids = await bids.GetAllAsync();
        foreach (var bid in allBids.Where(b => b.LotId == id))
            await bids.DeleteAsync(bid.Id);
        await lots.DeleteAsync(id);
    }

    // ───────────── Методи обчислень та агрегації LINQ (ЛР5 Завдання 2) ─────────────

    public async Task<AuctionLotStatistics> GetStatisticsAsync()
    {
        var all = await lots.GetAllAsync();
        if (all.Count == 0)
        {
            return new AuctionLotStatistics(0, 0, 0, 0, 0m, 0m, 0m, 0m);
        }

        var total = all.Count;
        var active = all.Count(l => l.Status == LotStatus.Active);
        var draft = all.Count(l => l.Status == LotStatus.Draft);
        var awaitingPayment = all.Count(l => l.Status == LotStatus.AwaitingPayment);
        var totalVolume = all.Sum(l => l.StartingPrice);
        var avgPrice = Math.Round(all.Average(l => l.StartingPrice), 2);
        var maxPrice = all.Max(l => l.StartingPrice);
        var minPrice = all.Min(l => l.StartingPrice);

        return new AuctionLotStatistics(total, active, draft, awaitingPayment, totalVolume, avgPrice, maxPrice, minPrice);
    }

    public async Task<IReadOnlyList<AuctionLot>> GetTopExpensiveLotsAsync(int count)
    {
        if (count <= 0)
            throw new ArgumentException("Кількість лотів має бути більшою за нуль.", nameof(count));

        var all = await lots.GetAllAsync();
        return all
            .OrderByDescending(l => l.CurrentPrice > 0 ? l.CurrentPrice : l.StartingPrice)
            .Take(count)
            .ToList();
    }

    public async Task<decimal> CalculateTotalStartingPriceBySellerAsync(int sellerId)
    {
        if (await sellers.GetByIdAsync(sellerId) is null)
            throw AuctionException.NotFound("Продавця", sellerId);

        var all = await lots.GetAllAsync();
        return all
            .Where(l => l.SellerId == sellerId)
            .Sum(l => l.StartingPrice);
    }
}
