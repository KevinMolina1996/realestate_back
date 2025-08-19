using RealEstate.Application.Dtos;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Interfaces;

public interface IPropertyService
{
    Task<IEnumerable<Property>> GetAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);
    Task<PropertyWithOwnerDto?> GetByIdAsync(string id);
    Task<string> AddAsync(PropertyDto dto, string hostBase);
    Task UpdateAsync(string propertyId, PropertyUpdateDto dto);
}