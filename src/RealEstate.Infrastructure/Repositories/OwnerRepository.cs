using MongoDB.Driver;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Infrastructure.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly IMongoCollection<Owner> _collection;

    public OwnerRepository(IMongoContext context)
    {
        _collection = context.GetCollection<Owner>("owners");
    }

    public async Task<string> AddAsync(Owner owner)
    {
        await _collection.InsertOneAsync(owner);
        return owner.IdOwner;
    }

    public async Task<Owner?> GetByIdAsync(string id)
    {
        return await _collection.Find(o => o.IdOwner == id).FirstOrDefaultAsync();
    }
}