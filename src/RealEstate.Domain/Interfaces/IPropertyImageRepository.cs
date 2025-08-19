using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Interfaces;

public interface IPropertyImageRepository
{
    Task AddImageAsync(string propertyId, PropertyImage image);
    Task UpdateImageStatusAsync(string propertyId, string imageId, bool enabled);
}