using OnlineAuction.Api.Models;
using OnlineAuction.Api.Storage;

namespace OnlineAuction.Api.Services;

public class SellerService(IRepository<Seller> sellers, IRepository<AuctionLot> lots) : ISellerService
{
    public async Task<IReadOnlyList<Seller>> GetAllAsync() => await sellers.GetAllAsync();

    public async Task<Seller> GetAsync(int id) =>
        await sellers.GetByIdAsync(id) ?? throw AuctionException.NotFound("Продавця", id);

    public async Task<Seller> CreateAsync(Seller seller)
    {
        seller.Id = 0;
        seller.RegisteredAt = DateTime.UtcNow;
        return await sellers.AddAsync(seller);
    }

    public async Task<Seller> UpdateAsync(int id, Seller seller)
    {
        var existing = await GetAsync(id);
        existing.Name = seller.Name;
        existing.Email = seller.Email;
        existing.Phone = seller.Phone;
        existing.IsVerified = seller.IsVerified;
        await sellers.UpdateAsync(existing);
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        await GetAsync(id);
        var allLots = await lots.GetAllAsync();
        if (allLots.Any(l => l.SellerId == id))
            throw AuctionException.Conflict("Неможливо видалити продавця, у якого є лоти.");
        await sellers.DeleteAsync(id);
    }
}
