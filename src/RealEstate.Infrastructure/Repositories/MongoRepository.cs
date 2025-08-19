using MongoDB.Driver;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Infrastructure.Repositories;

public class MongoRepository<T> : IMongoRepository<T>
{
    public IMongoCollection<T> Collection { get; }

    public MongoRepository(IMongoDatabase database, string collectionName)
    {
        Collection = database.GetCollection<T>(collectionName);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
        => await Collection.Find(Builders<T>.Filter.Empty).ToListAsync();

    public async Task<T?> GetByIdAsync(string id)
        => await Collection.Find(Builders<T>.Filter.Eq("Id", id)).FirstOrDefaultAsync();

    public async Task AddAsync(T entity)
        => await Collection.InsertOneAsync(entity);

    public async Task UpdateAsync(T entity)
    {
        var id = entity?.GetType().GetProperty("Id")?.GetValue(entity)?.ToString();
        if (id is not null)
            await Collection.ReplaceOneAsync(Builders<T>.Filter.Eq("Id", id), entity);
    }

    public async Task DeleteAsync(string id)
        => await Collection.DeleteOneAsync(Builders<T>.Filter.Eq("Id", id));
}