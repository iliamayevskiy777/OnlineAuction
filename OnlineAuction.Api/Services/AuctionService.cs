using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Storage;
namespace OnlineAuction.Api.Services;

public class AuctionService(
    IRepository<Seller> sellers,
    IRepository<AuctionLot> lots,
    IRepository<Bid> bids,
    ILogger<AuctionService> logger) : IAuctionService
{
    // ───────────── Задача 1: публікація лота та відкриття торгів ─────────────
    public async Task<AuctionLot> PublishAsync(int lotId, PublishLotRequest request)
    {
        var lot = await lots.GetByIdAsync(lotId) ?? throw AuctionException.NotFound("Лот", lotId);
        if (lot.Status != LotStatus.Draft)
            throw AuctionException.Conflict("Опублікувати можна лише лот у статусі Draft.");

        var seller = await sellers.GetByIdAsync(lot.SellerId)
            ?? throw AuctionException.NotFound("Продавця", lot.SellerId);

        // Цінні категорії — лише для верифікованих продавців
        if (lot.Category != LotCategory.Other && !seller.IsVerified)
            throw new AuctionException(
                "Для продажу цінних категорій продавець повинен мати підтверджену верифікацію профілю.", 403);

        if (lot.StartingPrice <= 0)
            throw new AuctionException("Стартова ціна має бути більшою за нуль.");
        if (lot.BidStep < lot.StartingPrice * AuctionRules.MinBidStepRatio)
            throw new AuctionException("Крок ставки має бути не меншим за 5% від стартової ціни.");

        var now = DateTime.UtcNow;
        lot.StartTime = now;
        lot.EndTime = now.AddDays(request.DurationDays);   // 1–14 діб => завжди в майбутньому
        lot.CurrentPrice = lot.StartingPrice;              // Стартова ціна = поточна найвища пропозиція
        lot.CurrentBidId = null;
        lot.Status = LotStatus.Active;

        await lots.UpdateAsync(lot);
        logger.LogInformation("Лот {LotId} опубліковано до {End:u}", lot.Id, lot.EndTime);
        return lot;
    }

    // ───────────── Задача 2: прийом ставки + Soft Close ─────────────
    public async Task<PlaceBidResult> PlaceBidAsync(int lotId, BidRequest request)
    {
        var lot = await lots.GetByIdAsync(lotId) ?? throw AuctionException.NotFound("Лот", lotId);
        var now = DateTime.UtcNow;

        if (lot.Status != LotStatus.Active || lot.EndTime is null || now >= lot.EndTime)
            throw AuctionException.Conflict("Ставки приймаються лише на лот у статусі Active до завершення торгів.");

        var seller = await sellers.GetByIdAsync(lot.SellerId);
        if (seller is not null &&
            string.Equals(seller.Email, request.BidderEmail, StringComparison.OrdinalIgnoreCase))
            throw new AuctionException("Продавець не може робити ставки на власний лот.", 403);

        var minAmount = lot.CurrentPrice + lot.BidStep;
        if (request.Amount < minAmount)
            throw new AuctionException(
                $"Ставка має бути не меншою за {minAmount} (поточна ціна {lot.CurrentPrice} + крок {lot.BidStep}).");

        // Скасувати попередню найвищу ставку та повернути депозит
        int? outbidId = null;
        if (lot.CurrentBidId is int prevId && await bids.GetByIdAsync(prevId) is { } prev)
        {
            prev.Status = BidStatus.Outbid;
            prev.DepositStatus = DepositStatus.Released;
            await bids.UpdateAsync(prev);
            outbidId = prev.Id;
        }

        var bid = await bids.AddAsync(new Bid
        {
            LotId = lot.Id,
            BidderName = request.BidderName,
            BidderEmail = request.BidderEmail,
            Amount = request.Amount,
            DepositAmount = Math.Round(request.Amount * AuctionRules.DepositRate, 2),
            DepositStatus = DepositStatus.Held,
            Status = BidStatus.Leading,
            PlacedAt = now
        });

        lot.CurrentPrice = request.Amount;
        lot.CurrentBidId = bid.Id;

        // Soft Close: ставка менш ніж за 2 хв до кінця => +3 хв
        var softClose = false;
        if (lot.EndTime.Value - now < AuctionRules.SoftCloseWindow)
        {
            lot.EndTime = lot.EndTime.Value.Add(AuctionRules.SoftCloseExtension);
            softClose = true;
        }

        await lots.UpdateAsync(lot);
        return new PlaceBidResult(bid, lot.CurrentPrice, lot.EndTime.Value, softClose, outbidId);
    }

    // ───────────── Задача 3: закриття торгів та угода ─────────────
    public async Task<CloseLotResult> CloseLotAsync(int lotId)
    {
        var lot = await lots.GetByIdAsync(lotId) ?? throw AuctionException.NotFound("Лот", lotId);
        if (lot.Status != LotStatus.Active)
            throw AuctionException.Conflict("Закрити можна лише лот у статусі Active.");
        if (lot.EndTime is null || DateTime.UtcNow < lot.EndTime)
            throw AuctionException.Conflict($"Торги ще тривають, завершення о {lot.EndTime:u}.");

        await SettleAsync(lot, DateTime.UtcNow);
        return new CloseLotResult(lot, lot.Status == LotStatus.AwaitingPayment ? BuildInvoice(lot) : null);
    }

    public async Task<int> CloseExpiredLotsAsync()
    {
        var now = DateTime.UtcNow;
        var all = await lots.GetAllAsync();
        var expired = all
            .Where(l => l.Status == LotStatus.Active && l.EndTime is not null && l.EndTime <= now)
            .ToList();
        foreach (var lot in expired)
            await SettleAsync(lot, now);
        return expired.Count;
    }

    public async Task<InvoiceDto> GetInvoiceAsync(int lotId)
    {
        var lot = await lots.GetByIdAsync(lotId) ?? throw AuctionException.NotFound("Лот", lotId);
        if (lot.Status != LotStatus.AwaitingPayment)
            throw AuctionException.Conflict("Інвойс існує лише для лота у статусі AwaitingPayment.");
        return BuildInvoice(lot);
    }

    public async Task<AuctionLot> DevSetEndTimeAsync(int lotId, int minutesFromNow)
    {
        var lot = await lots.GetByIdAsync(lotId) ?? throw AuctionException.NotFound("Лот", lotId);
        if (lot.Status != LotStatus.Active)
            throw AuctionException.Conflict("Змінити час можна лише для Active-лота.");
        lot.EndTime = DateTime.UtcNow.AddMinutes(minutesFromNow);
        await lots.UpdateAsync(lot);
        return lot;
    }

    // ───────────── Приватні хелпери ─────────────
    private async Task SettleAsync(AuctionLot lot, DateTime now)
    {
        var allBids = await bids.GetAllAsync();
        var lotBids = allBids.Where(b => b.LotId == lot.Id).ToList();
        var top = lotBids.FirstOrDefault(b => b.Id == lot.CurrentBidId)
                  ?? lotBids.OrderByDescending(b => b.Amount).FirstOrDefault();

        var reserveMet = lot.ReservePrice is null || (top is not null && top.Amount >= lot.ReservePrice);

        if (top is null || !reserveMet)
        {
            lot.Status = LotStatus.Unsold;
            foreach (var b in lotBids)
            {
                b.Status = BidStatus.Lost;
                b.DepositStatus = DepositStatus.Released;
                await bids.UpdateAsync(b);
            }
            await lots.UpdateAsync(lot);
            logger.LogInformation("Лот {LotId}: торги не відбулися (Unsold)", lot.Id);
            return;
        }

        foreach (var b in lotBids)
        {
            if (b.Id == top.Id)
            {
                b.Status = BidStatus.Won;
                b.DepositStatus = DepositStatus.Applied;   // Депозит зараховується в оплату
            }
            else
            {
                b.Status = BidStatus.Lost;
                b.DepositStatus = DepositStatus.Released;
            }
            await bids.UpdateAsync(b);
        }

        lot.Status = LotStatus.AwaitingPayment;
        lot.FinalPrice = top.Amount;
        lot.PlatformCommission = Math.Round(top.Amount * AuctionRules.CommissionRate, 2);
        lot.TotalToPay = top.Amount + lot.PlatformCommission;
        lot.WinnerEmail = top.BidderEmail;
        lot.InvoiceIssuedAt = now;
        await lots.UpdateAsync(lot);

        // Імітація надсилання інвойсу переможцю
        logger.LogInformation(
            "Інвойс по лоту {LotId} надіслано {Email}: молоток {Hammer}, комісія {Fee}, до сплати {Total}",
            lot.Id, lot.WinnerEmail, lot.FinalPrice, lot.PlatformCommission, lot.TotalToPay);
    }

    private static InvoiceDto BuildInvoice(AuctionLot lot) => new(
        lot.Id, lot.Title, lot.WinnerEmail!, lot.FinalPrice!.Value, AuctionRules.CommissionRate,
        lot.PlatformCommission!.Value, lot.TotalToPay!.Value, lot.InvoiceIssuedAt!.Value);
}
