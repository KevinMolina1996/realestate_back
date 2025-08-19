using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Interfaces;

public interface IPropertyRepository
{
    Task<IEnumerable<Property>> GetAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);
    Task<Property?> GetByCodeInternalAsync(string codeInternal);
    Task<Property?> GetByIdAsync(string id);
    Task<Property?> GetByAddressAsync(string address);
    Task<string>  AddAsync(Property property);
    Task UpdateAsync(Property property);
    Task DeleteAsync(string id);
}