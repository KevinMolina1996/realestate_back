using RealEstate.Application.Dtos;

namespace RealEstate.Application.Interfaces;

public interface IOwnerService
{
    Task<string> AddAsync(OwnerDto dto);
    Task<OwnerDto?> GetByIdAsync(string id);
}