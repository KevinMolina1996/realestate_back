using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Interfaces;

public interface IOwnerRepository
{
    Task<string> AddAsync(Owner owner);
    Task<Owner?> GetByIdAsync(string id);
}