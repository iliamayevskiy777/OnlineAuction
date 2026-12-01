using System.Net;
using System.Net.Http.Json;
using MongoDB.Driver;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using Xunit;

namespace OnlineAuction.Tests.Task4_IntegrationTests;

/// <summary>
/// Завдання 4 — Інтеграційне тестування трирівневої архітектури:
/// HttpClient -> Controller -> Service -> Repository -> MongoDB (Mongo2Go).
/// Покриває сценарії 200 OK, 201 Created, 204 No Content, 400 Bad Request, 404 Not Found
/// та пряму верифікацію стану документів у MongoDB.
/// </summary>
public class SellersControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly IMongoCollection<Seller> _sellerCollection;

    public SellersControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _sellerCollection = factory.Database.GetCollection<Seller>("Seller");
    }

    public async Task InitializeAsync()
    {
        // Повне очищення тестової БД перед кожним тестом (ізоляція)
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    // =========================================================================
    // 1. Успішні сценарії (200 OK, 201 Created, 204 No Content)
    // =========================================================================

    [Fact]
    public async Task GetAll_WhenSellersExist_Returns200OkWithListOfSellers()
    {
        // Arrange
        var seller1 = new Seller { Id = 1, Name = "Antique Vault", Email = "vault@auction.ua", RegisteredAt = DateTime.UtcNow };
        var seller2 = new Seller { Id = 2, Name = "Vintage Art", Email = "art@auction.ua", RegisteredAt = DateTime.UtcNow };
        await _sellerCollection.InsertManyAsync(new[] { seller1, seller2 });

        // Act
        var response = await _client.GetAsync("/api/sellers");

        // Assert (AAA)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var list = await response.Content.ReadFromJsonAsync<List<SellerResponseDto>>();
        Assert.NotNull(list);
        Assert.Equal(2, list.Count);
        Assert.Contains(list, s => s.Email == "vault@auction.ua");
        Assert.Contains(list, s => s.Email == "art@auction.ua");
    }

    [Fact]
    public async Task GetById_ExistingSeller_Returns200OkWithMatchingSeller()
    {
        // Arrange
        const int sellerId = 10;
        var seller = new Seller
        {
            Id = sellerId,
            Name = "Rare Coins Store",
            Email = "coins@auction.ua",
            Phone = "+380501234567",
            IsVerified = true,
            RegisteredAt = DateTime.UtcNow
        };
        await _sellerCollection.InsertOneAsync(seller);

        // Act
        var response = await _client.GetAsync($"/api/sellers/{sellerId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<SellerResponseDto>();
        Assert.NotNull(result);
        Assert.Equal(sellerId, result.Id);
        Assert.Equal("Rare Coins Store", result.Name);
        Assert.Equal("coins@auction.ua", result.Email);
        Assert.True(result.IsVerified);
    }

    [Fact]
    public async Task Create_ValidRequest_Returns201CreatedAndPersistsDocumentInMongo()
    {
        // Arrange
        var newSellerRequest = new SellerRequestDto
        {
            Name = "Odesa Antiques",
            Email = "odesa@auction.ua",
            Phone = "+380671112233",
            IsVerified = true
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/sellers", newSellerRequest);

        // Assert (HTTP status and payload)
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var createdDto = await response.Content.ReadFromJsonAsync<SellerResponseDto>();
        Assert.NotNull(createdDto);
        Assert.True(createdDto.Id > 0, "Id має бути згенеровано автоінкрементом.");
        Assert.Equal("Odesa Antiques", createdDto.Name);
        Assert.Equal("odesa@auction.ua", createdDto.Email);

        // Assert (Фактичне збереження в MongoDB)
        var persistedSeller = await _sellerCollection.Find(s => s.Id == createdDto.Id).FirstOrDefaultAsync();
        Assert.NotNull(persistedSeller);
        Assert.Equal("Odesa Antiques", persistedSeller.Name);
        Assert.Equal("odesa@auction.ua", persistedSeller.Email);
        Assert.Equal("+380671112233", persistedSeller.Phone);
        Assert.True(persistedSeller.IsVerified);
    }

    [Fact]
    public async Task Update_ExistingSeller_Returns200OkAndUpdatesDocumentInMongo()
    {
        // Arrange
        const int sellerId = 5;
        var initial = new Seller
        {
            Id = sellerId,
            Name = "Kyiv Antiques",
            Email = "kyiv@auction.ua",
            Phone = "+380501111111",
            IsVerified = false,
            RegisteredAt = DateTime.UtcNow
        };
        await _sellerCollection.InsertOneAsync(initial);

        var updateRequest = new SellerRequestDto
        {
            Name = "Kyiv Royal Antiques",
            Email = "kyiv.royal@auction.ua",
            Phone = "+380509999999",
            IsVerified = true
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/sellers/{sellerId}", updateRequest);

        // Assert (HTTP)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updatedDto = await response.Content.ReadFromJsonAsync<SellerResponseDto>();
        Assert.NotNull(updatedDto);
        Assert.Equal("Kyiv Royal Antiques", updatedDto.Name);
        Assert.Equal("kyiv.royal@auction.ua", updatedDto.Email);
        Assert.True(updatedDto.IsVerified);

        // Assert (Перевірка оновленого стану в базі даних)
        var mongoDoc = await _sellerCollection.Find(s => s.Id == sellerId).FirstOrDefaultAsync();
        Assert.NotNull(mongoDoc);
        Assert.Equal("Kyiv Royal Antiques", mongoDoc.Name);
        Assert.Equal("kyiv.royal@auction.ua", mongoDoc.Email);
        Assert.True(mongoDoc.IsVerified);
    }

    [Fact]
    public async Task Delete_ExistingSellerWithoutLots_Returns204NoContentAndRemovesFromMongo()
    {
        // Arrange
        const int sellerId = 8;
        var seller = new Seller { Id = sellerId, Name = "Temporary Seller", Email = "temp@auction.ua", RegisteredAt = DateTime.UtcNow };
        await _sellerCollection.InsertOneAsync(seller);

        // Act
        var response = await _client.DeleteAsync($"/api/sellers/{sellerId}");

        // Assert (HTTP)
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Assert (Перевірка фактичного видалення з MongoDB)
        var mongoDoc = await _sellerCollection.Find(s => s.Id == sellerId).FirstOrDefaultAsync();
        Assert.Null(mongoDoc);
    }

    // =========================================================================
    // 2. Негативні сценарії: 400 Bad Request (Помилки валідації FluentValidation)
    // =========================================================================

    [Fact]
    public async Task Create_EmptyName_Returns400BadRequestAndDoesNotPersistInMongo()
    {
        // Arrange
        var invalidRequest = new SellerRequestDto
        {
            Name = "", // Некоректне порожнє ім'я
            Email = "valid@auction.ua"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/sellers", invalidRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        // Перевіряємо, що документ НЕ потрапив у базу даних
        var count = await _sellerCollection.CountDocumentsAsync(FilterDefinition<Seller>.Empty);
        Assert.Equal(0, count);
    }

    [Fact]
    public async Task Create_MalformedEmail_Returns400BadRequest()
    {
        // Arrange
        var invalidRequest = new SellerRequestDto
        {
            Name = "John Doe",
            Email = "invalid-email-without-at-and-domain"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/sellers", invalidRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // =========================================================================
    // 3. Звернення до неіснуючих ресурсів: 404 Not Found
    // =========================================================================

    [Fact]
    public async Task GetById_NonExistentSeller_Returns404NotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/sellers/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_NonExistentSeller_Returns404NotFound()
    {
        // Arrange
        var updateRequest = new SellerRequestDto
        {
            Name = "Ghost Seller",
            Email = "ghost@auction.ua"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/sellers/99999", updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistentSeller_Returns404NotFound()
    {
        // Act
        var response = await _client.DeleteAsync("/api/sellers/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
