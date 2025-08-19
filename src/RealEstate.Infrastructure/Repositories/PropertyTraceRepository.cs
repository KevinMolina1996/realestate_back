using MongoDB.Bson;
using MongoDB.Driver;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Infrastructure.Repositories;

public class PropertyTraceRepository : IPropertyTraceRepository
{
    private readonly IMongoCollection<Property> _collection;

    public PropertyTraceRepository(IMongoContext context)
    {
        _collection = context.GetCollection<Property>("properties");
    }

    public async Task AddAsync(string propertyId, PropertyTrace trace)
    {
        trace.IdPropertyTrace = ObjectId.GenerateNewId().ToString();

        var update = Builders<Property>.Update
            .Push(p => p.Traces, trace);

        await _collection.UpdateOneAsync(
            p => p.IdProperty == propertyId,
            update);
    }
}