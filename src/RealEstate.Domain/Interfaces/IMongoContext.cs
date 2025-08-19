using MongoDB.Driver;

namespace RealEstate.Domain.Interfaces;

public interface IMongoContext
{
    IMongoCollection<T> GetCollection<T>(string name);
}