using MongoDB.Driver;

namespace OnlineAuction.Api.Data;

public class MongoDbClient
{
    private static readonly Lazy<MongoDbClient> _instance = new(() => new MongoDbClient());
    public static MongoDbClient Instance => _instance.Value;

    private readonly IMongoDatabase _db;

    private MongoDbClient()
    {

        var connectionString =
            Environment.GetEnvironmentVariable("MONGO_URL")
            ?? "mongodb+srv://iliamayevskiy_db_user:1234567890@cluster0.zuptn76.mongodb.net/?compressors=zlib";

        var settings = MongoClientSettings.FromConnectionString(connectionString);

        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);

        var client = new MongoClient(settings);
        _db = client.GetDatabase("OnlineAuction");
    }

    public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
    public IMongoDatabase Database => _db;
}