using MongoDB.Driver;

namespace RealEstate.Domain.Interfaces;

public interface IMongoRepository<T> : IRepository<T>
{
    IMongoCollection<T> Collection { get; }
}