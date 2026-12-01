using AutoMapper;
using Moq;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Mappings;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Services;
using OnlineAuction.Api.Storage;
using Xunit;

namespace OnlineAuction.Tests.Task2_ServiceTests;

/// <summary>
/// Завдання 2 — Юніт-тестування сервісу трирівневої архітектури (AuctionLotService)
/// з використанням Moq для повної ізоляції від бази даних MongoDB.
/// </summary>
public class AuctionLotServiceTests
{
    private readonly Mock<IRepository<AuctionLot>> _mockLotRepo;
    private readonly Mock<IRepository<Seller>> _mockSellerRepo;
    private readonly Mock<IRepository<Bid>> _mockBidRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly AuctionLotService _service;

    public AuctionLotServiceTests()
    {
        _mockLotRepo = new Mock<IRepository<AuctionLot>>();
        _mockSellerRepo = new Mock<IRepository<Seller>>();
        _mockBidRepo = new Mock<IRepository<Bid>>();
        _mockMapper = new Mock<IMapper>();

        _mockMapper.Setup(m => m.Map<AuctionLot>(It.IsAny<AuctionLotRequest>()))
            .Returns((AuctionLotRequest req) => new AuctionLot
            {
                SellerId = req.SellerId,
                Title = req.Title,
                StartingPrice = req.StartingPrice,
                BidStep = req.BidStep,
                Category = req.Category
            });

        _service = new AuctionLotService(
            _mockLotRepo.Object,
            _mockSellerRepo.Object,
            _mockBidRepo.Object,
            _mockMapper.Object);
    }

    // =========================================================================
    // 1. Тестування обчислень та агрегацій над колекціями (LINQ)
    // =========================================================================

    [Fact]
    public async Task GetStatisticsAsync_PopulatedCollection_ReturnsCorrectAggregatedValues()
    {
        // Arrange
        var testLots = new List<AuctionLot>
        {
            new() { Id = 1, Status = LotStatus.Active, StartingPrice = 1000m, CurrentPrice = 1200m },
            new() { Id = 2, Status = LotStatus.Draft, StartingPrice = 500m, CurrentPrice = 500m },
            new() { Id = 3, Status = LotStatus.AwaitingPayment, StartingPrice = 2500m, CurrentPrice = 3000m },
            new() { Id = 4, Status = LotStatus.Active, StartingPrice = 1500m, CurrentPrice = 1800m }
        };
        _mockLotRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(testLots);

        // Act
        var stats = await _service.GetStatisticsAsync();

        // Assert (AAA)
        Assert.NotNull(stats);
        Assert.Equal(4, stats.TotalLots);
        Assert.Equal(2, stats.ActiveLots);
        Assert.Equal(1, stats.DraftLots);
        Assert.Equal(1, stats.AwaitingPaymentLots);
        Assert.Equal(5500m, stats.TotalStartingVolume);
        Assert.Equal(1375.00m, stats.AverageStartingPrice);
        Assert.Equal(2500m, stats.MaxStartingPrice);
        Assert.Equal(500m, stats.MinStartingPrice);

        // Verify repository interaction
        _mockLotRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetStatisticsAsync_EmptyCollection_ReturnsZeroStatisticsWithoutExceptions()
    {
        // Arrange
        _mockLotRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<AuctionLot>());

        // Act
        var stats = await _service.GetStatisticsAsync();

        // Assert
        Assert.NotNull(stats);
        Assert.Equal(0, stats.TotalLots);
        Assert.Equal(0, stats.ActiveLots);
        Assert.Equal(0m, stats.TotalStartingVolume);
        Assert.Equal(0m, stats.AverageStartingPrice);
        _mockLotRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTopExpensiveLotsAsync_ValidCount_ReturnsTopLotsOrderedByPriceDescending()
    {
        // Arrange
        var testLots = new List<AuctionLot>
        {
            new() { Id = 1, Title = "Lot A", StartingPrice = 500m, CurrentPrice = 600m },
            new() { Id = 2, Title = "Lot B", StartingPrice = 3000m, CurrentPrice = 3500m },
            new() { Id = 3, Title = "Lot C", StartingPrice = 1500m, CurrentPrice = 2000m },
            new() { Id = 4, Title = "Lot D", StartingPrice = 100m, CurrentPrice = 100m }
        };
        _mockLotRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(testLots);

        // Act
        var topLots = await _service.GetTopExpensiveLotsAsync(2);

        // Assert
        Assert.NotNull(topLots);
        Assert.Equal(2, topLots.Count);
        Assert.Equal("Lot B", topLots[0].Title);
        Assert.Equal(3500m, topLots[0].CurrentPrice);
        Assert.Equal("Lot C", topLots[1].Title);
        Assert.Equal(2000m, topLots[1].CurrentPrice);

        _mockLotRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public async Task GetTopExpensiveLotsAsync_NonPositiveCount_ThrowsArgumentException(int count)
    {
        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.GetTopExpensiveLotsAsync(count));
        Assert.Contains("Кількість лотів має бути більшою за нуль", ex.Message);
        _mockLotRepo.Verify(r => r.GetAllAsync(), Times.Never);
    }

    [Fact]
    public async Task CalculateTotalStartingPriceBySellerAsync_ExistingSeller_CalculatesSumOfSellerLots()
    {
        // Arrange
        const int sellerId = 7;
        var seller = new Seller { Id = sellerId, Name = "Antique Dealer", Email = "dealer@auction.ua" };
        var testLots = new List<AuctionLot>
        {
            new() { Id = 1, SellerId = sellerId, StartingPrice = 1200m },
            new() { Id = 2, SellerId = 999, StartingPrice = 5000m },
            new() { Id = 3, SellerId = sellerId, StartingPrice = 800m }
        };

        _mockSellerRepo.Setup(r => r.GetByIdAsync(sellerId)).ReturnsAsync(seller);
        _mockLotRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(testLots);

        // Act
        var total = await _service.CalculateTotalStartingPriceBySellerAsync(sellerId);

        // Assert
        Assert.Equal(2000m, total);
        _mockSellerRepo.Verify(r => r.GetByIdAsync(sellerId), Times.Once);
        _mockLotRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CalculateTotalStartingPriceBySellerAsync_NonExistentSeller_ThrowsAuctionException()
    {
        // Arrange
        const int nonExistentSellerId = 404;
        _mockSellerRepo.Setup(r => r.GetByIdAsync(nonExistentSellerId)).ReturnsAsync((Seller?)null);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<AuctionException>(() =>
            _service.CalculateTotalStartingPriceBySellerAsync(nonExistentSellerId));
        Assert.Equal(404, ex.StatusCode);
        Assert.Contains("Продавця з Id=404 не знайдено", ex.Message);

        _mockSellerRepo.Verify(r => r.GetByIdAsync(nonExistentSellerId), Times.Once);
        _mockLotRepo.Verify(r => r.GetAllAsync(), Times.Never);
    }

    // =========================================================================
    // 2. Тестування створення лота та перевірки викликів репозиторію (Verify)
    // =========================================================================

    [Fact]
    public async Task CreateAsync_ValidSeller_CreatesDraftLotAndCallsRepositoryAdd()
    {
        // Arrange
        const int sellerId = 1;
        var seller = new Seller { Id = sellerId, Name = "Fine Art Gallery" };
        var request = new AuctionLotRequest
        {
            SellerId = sellerId,
            Title = "Starry Night Print",
            StartingPrice = 250m,
            BidStep = 25m,
            Category = LotCategory.Art
        };

        _mockSellerRepo.Setup(r => r.GetByIdAsync(sellerId)).ReturnsAsync(seller);
        _mockLotRepo.Setup(r => r.AddAsync(It.IsAny<AuctionLot>()))
            .ReturnsAsync((AuctionLot lot) => { lot.Id = 101; return lot; });

        // Act
        var created = await _service.CreateAsync(request);

        // Assert
        Assert.NotNull(created);
        Assert.Equal(101, created.Id);
        Assert.Equal(LotStatus.Draft, created.Status);
        Assert.Equal(250m, created.CurrentPrice);
        Assert.Equal("Starry Night Print", created.Title);

        _mockSellerRepo.Verify(r => r.GetByIdAsync(sellerId), Times.Once);
        _mockLotRepo.Verify(r => r.AddAsync(It.Is<AuctionLot>(l =>
            l.SellerId == sellerId &&
            l.StartingPrice == 250m &&
            l.Status == LotStatus.Draft)), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_SellerNotFound_ThrowsAuctionExceptionAndNeverCallsAdd()
    {
        // Arrange
        var request = new AuctionLotRequest
        {
            SellerId = 999,
            Title = "Unknown Seller Lot",
            StartingPrice = 100m
        };
        _mockSellerRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Seller?)null);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<AuctionException>(() => _service.CreateAsync(request));
        Assert.Equal(404, ex.StatusCode);

        _mockSellerRepo.Verify(r => r.GetByIdAsync(999), Times.Once);
        _mockLotRepo.Verify(r => r.AddAsync(It.IsAny<AuctionLot>()), Times.Never);
    }

    // =========================================================================
    // 3. Тестування видалення лота з каскадним видаленням ставок
    // =========================================================================

    [Fact]
    public async Task DeleteAsync_DraftLot_DeletesAssociatedBidsAndLot()
    {
        // Arrange
        const int lotId = 5;
        var lot = new AuctionLot { Id = lotId, Status = LotStatus.Draft };
        var associatedBids = new List<Bid>
        {
            new() { Id = 10, LotId = lotId, Amount = 150m },
            new() { Id = 11, LotId = lotId, Amount = 200m },
            new() { Id = 12, LotId = 99, Amount = 500m }
        };

        _mockLotRepo.Setup(r => r.GetByIdAsync(lotId)).ReturnsAsync(lot);
        _mockBidRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(associatedBids);
        _mockBidRepo.Setup(r => r.DeleteAsync(It.IsAny<int>())).ReturnsAsync(true);
        _mockLotRepo.Setup(r => r.DeleteAsync(lotId)).ReturnsAsync(true);

        // Act
        await _service.DeleteAsync(lotId);

        // Assert & Verify
        _mockLotRepo.Verify(r => r.GetByIdAsync(lotId), Times.Once);
        _mockBidRepo.Verify(r => r.GetAllAsync(), Times.Once);
        _mockBidRepo.Verify(r => r.DeleteAsync(10), Times.Once);
        _mockBidRepo.Verify(r => r.DeleteAsync(11), Times.Once);
        _mockBidRepo.Verify(r => r.DeleteAsync(12), Times.Never);
        _mockLotRepo.Verify(r => r.DeleteAsync(lotId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ActiveLot_ThrowsConflictExceptionAndNeverDeletes()
    {
        // Arrange
        const int lotId = 8;
        var activeLot = new AuctionLot { Id = lotId, Status = LotStatus.Active };
        _mockLotRepo.Setup(r => r.GetByIdAsync(lotId)).ReturnsAsync(activeLot);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<AuctionException>(() => _service.DeleteAsync(lotId));
        Assert.Equal(409, ex.StatusCode);
        Assert.Contains("Не можна видалити лот зі статусом Active", ex.Message);

        _mockLotRepo.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        _mockBidRepo.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }
}
