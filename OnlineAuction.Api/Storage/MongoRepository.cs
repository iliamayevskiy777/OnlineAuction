using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using OnlineAuction.Api.Data;
using OnlineAuction.Api.Models;

namespace OnlineAuction.Api.Storage;

/// <summary>Лічильник для автоінкременту int Id (по одному документу на колекцію).</summary>
public class CounterDocument
{
    [BsonId]
    public string Id { get; set; } = string.Empty;
    public int Seq { get; set; }
}

/// <summary>Універсальне асинхронне сховище в MongoDB (Data Access Layer).</summary>
public class MongoRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly string _collectionName = typeof(T).Name;
    private readonly IMongoCollection<T> _collection;
    private readonly IMongoCollection<CounterDocument> _counters;

    public MongoRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<T>(_collectionName);
        _counters = database.GetCollection<CounterDocument>("counters");
    }

    public MongoRepository() : this(MongoDbClient.Instance.Database)
    {
    }

    private static FilterDefinition<T> ById(int id) => Builders<T>.Filter.Eq("_id", id);

    private async Task<int> NextIdAsync()
    {
        var update = Builders<CounterDocument>.Update.Inc(c => c.Seq, 1);
        var options = new FindOneAndUpdateOptions<CounterDocument>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };
        var result = await _counters
            .FindOneAndUpdateAsync<CounterDocument>(c => c.Id == _collectionName, update, options);
        return result.Seq;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync() =>
        await _collection.Find(FilterDefinition<T>.Empty).ToListAsync();

    public async Task<T?> GetByIdAsync(int id) =>
        await _collection.Find(ById(id)).FirstOrDefaultAsync();

    public async Task<T> AddAsync(T entity)
    {
        entity.Id = await NextIdAsync();
        await _collection.InsertOneAsync(entity);
        return entity;
    }

    public async Task<bool> UpdateAsync(T entity)
    {
        var result = await _collection.ReplaceOneAsync(ById(entity.Id), entity);
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _collection.DeleteOneAsync(ById(id));
        return result.DeletedCount > 0;
    }
}
