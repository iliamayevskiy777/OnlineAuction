using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mongo2Go;
using MongoDB.Driver;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Services;
using OnlineAuction.Api.Storage;

namespace OnlineAuction.Tests.Task4_IntegrationTests;

/// <summary>
/// WebApplicationFactory для інтеграційного тестування REST API.
/// Піднімає тестовий сервер ASP.NET Core у пам'яті та замінює MongoDB
/// на ізольований тимчасовий екземпляр Mongo2Go.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly MongoDbRunner _runner;
    public IMongoDatabase Database { get; }

    public CustomWebApplicationFactory()
    {
        // Запуск тимчасового сервера MongoDB (підтримка як стандартного, так і кастомного каталогу nuget)
        const string customNugetDir = @"D:\nuget_packages";
        _runner = Directory.Exists(customNugetDir)
            ? MongoDbRunner.Start(binariesSearchDirectory: customNugetDir)
            : MongoDbRunner.Start();

        var client = new MongoClient(_runner.ConnectionString);
        Database = client.GetDatabase("OnlineAuction_IntegrationTests");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Вимикаємо фонову службу автоматичного закриття лотів для повної детермінованості тестів
            var hosted = services.SingleOrDefault(d => d.ImplementationType == typeof(AuctionClosingService));
            if (hosted != null)
                services.Remove(hosted);

            // Заміна робочої IMongoDatabase на тестову Mongo2Go
            var dbDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IMongoDatabase));
            if (dbDescriptor != null)
                services.Remove(dbDescriptor);

            services.AddSingleton<IMongoDatabase>(_ => Database);

            // Перереєстрація репозиторіїв з тестовою базою даних
            services.AddSingleton<IRepository<Seller>>(new MongoRepository<Seller>(Database));
            services.AddSingleton<IRepository<AuctionLot>>(new MongoRepository<AuctionLot>(Database));
            services.AddSingleton<IRepository<Bid>>(new MongoRepository<Bid>(Database));
            services.AddSingleton<IRepository<User>>(new MongoRepository<User>(Database));
        });
    }

    /// <summary>Очищає всі колекції перед кожним тестовим сценарієм для повної ізоляції.</summary>
    public async Task ResetDatabaseAsync()
    {
        var collections = await Database.ListCollectionNames().ToListAsync();
        foreach (var col in collections)
        {
            await Database.DropCollectionAsync(col);
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _runner.Dispose();
        }
    }
}
