using AutoMapper;
using RealEstate.Application.Dtos;
using RealEstate.Application.Interfaces;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Application.Services;

public class OwnerService : IOwnerService
{
    private readonly IOwnerRepository _ownerRepository;
    private readonly IMapper _mapper;

    public OwnerService(IOwnerRepository ownerRepository, IMapper mapper)
    {
        _ownerRepository = ownerRepository;
        _mapper = mapper;
    }

    public Task<string> AddAsync(OwnerDto dto)
    {
        var owner = _mapper.Map<Owner>(dto);
        return _ownerRepository.AddAsync(owner);
    }

    public async Task<OwnerDto?> GetByIdAsync(string id)
    {
        var owner = await _ownerRepository.GetByIdAsync(id);
        return owner == null ? null : _mapper.Map<OwnerDto>(owner);
    }
}