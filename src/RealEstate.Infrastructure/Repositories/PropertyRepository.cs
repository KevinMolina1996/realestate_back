using MongoDB.Bson;
using MongoDB.Driver;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Infrastructure.Repositories;

public class PropertyRepository(IMongoContext context) : IPropertyRepository
{
    private readonly IMongoCollection<Property> _collection = context.GetCollection<Property>("properties");

    public async Task<IEnumerable<Property>> GetAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var filter = Builders<Property>.Filter.Empty;

        if (!string.IsNullOrEmpty(name))
            filter &= Builders<Property>.Filter.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"));

        if (!string.IsNullOrEmpty(address))
            filter &= Builders<Property>.Filter.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i"));

        if (minPrice.HasValue)
            filter &= Builders<Property>.Filter.Gte(p => p.Price, minPrice.Value);

        if (maxPrice.HasValue)
            filter &= Builders<Property>.Filter.Lte(p => p.Price, maxPrice.Value);

        return await _collection.Find(filter).ToListAsync();
    }

    public async Task<Property?> GetByCodeInternalAsync(string codeInternal)
        => await _collection.Find(p => p.CodeInternal == codeInternal).FirstOrDefaultAsync();

    public async Task<Property?> GetByIdAsync(string id)
        => await _collection.Find(p => p.IdProperty == id).FirstOrDefaultAsync();

    public async Task<Property?> GetByAddressAsync(string address)
        => await _collection.Find(p => p.Address == address).FirstOrDefaultAsync();

    public async Task<string> AddAsync(Property property)
    {
        if (string.IsNullOrEmpty(property.IdProperty))
            property.IdProperty = ObjectId.GenerateNewId().ToString();

        await _collection.InsertOneAsync(property);
        return property.IdProperty;
    }

    public async Task UpdateAsync(Property property)
        => await _collection.ReplaceOneAsync(p => p.IdProperty == property.IdProperty, property);

    public async Task DeleteAsync(string id)
        => await _collection.DeleteOneAsync(p => p.IdProperty == id);
}