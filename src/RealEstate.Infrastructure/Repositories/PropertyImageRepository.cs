using MongoDB.Bson;
using MongoDB.Driver;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Infrastructure.Repositories;

public class PropertyImageRepository : IPropertyImageRepository
{
    private readonly IMongoCollection<Property> _collection;

    public PropertyImageRepository(IMongoContext context)
    {
        _collection = context.GetCollection<Property>("properties");
    }

    public async Task AddImageAsync(string propertyId, PropertyImage image)
    {
        image.IdPropertyImage = ObjectId.GenerateNewId().ToString();

        var update = Builders<Property>.Update
            .Set(p => p.Image, image);

        await _collection.UpdateOneAsync(
            p => p.IdProperty == propertyId,
            update);
    }

    public async Task UpdateImageStatusAsync(string propertyId, string imageId, bool enabled)
    {
        var filter = Builders<Property>.Filter.And(
            Builders<Property>.Filter.Eq(p => p.IdProperty, propertyId),
            Builders<Property>.Filter.Eq(p => p.Image.IdPropertyImage, imageId)
        );

        var update = Builders<Property>.Update
            .Set("Images.$.Enabled", enabled);

        await _collection.UpdateOneAsync(filter, update);
    }
}