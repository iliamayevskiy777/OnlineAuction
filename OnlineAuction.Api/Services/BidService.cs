using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Storage;

namespace OnlineAuction.Api.Services;

public class BidService(IRepository<Bid> bids, IRepository<AuctionLot> lots) : IBidService
{
    public async Task<IReadOnlyList<Bid>> GetAllAsync(int? lotId)
    {
        var all = await bids.GetAllAsync();
        return all.Where(b => lotId is null || b.LotId == lotId).OrderBy(b => b.Id).ToList();
    }

    public async Task<IReadOnlyList<Bid>> GetByLotAsync(int lotId)
    {
        if (await lots.GetByIdAsync(lotId) is null)
            throw AuctionException.NotFound("Лот", lotId);
        return await GetAllAsync(lotId);
    }

    public async Task<Bid> GetAsync(int id) =>
        await bids.GetByIdAsync(id) ?? throw AuctionException.NotFound("Ставку", id);

    public async Task<Bid> UpdateContactAsync(int id, BidContactUpdateRequest request)
    {
        var bid = await GetAsync(id);
        bid.BidderName = request.BidderName;
        bid.BidderEmail = request.BidderEmail;
        await bids.UpdateAsync(bid);
        return bid;
    }

    public async Task DeleteAsync(int id)
    {
        var bid = await GetAsync(id);
        var lot = await lots.GetByIdAsync(bid.LotId);
        if (lot is not null && lot.Status is LotStatus.Active or LotStatus.AwaitingPayment)
            throw AuctionException.Conflict("Не можна видалити ставку лота зі статусом Active або AwaitingPayment.");
        await bids.DeleteAsync(id);
    }
}
