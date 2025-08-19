using RealEstate.Application.Dtos;
using RealEstate.Application.Interfaces;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Exceptions;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Application.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IOwnerRepository _ownerRepository;
    private readonly IPropertyImageRepository _propertyImageRepository;
    private readonly IPropertyTraceRepository _propertyTraceRepository;
    private readonly IImageService _imageService;

    public PropertyService(
        IPropertyRepository propertyRepository,
        IOwnerRepository ownerRepository,
        IPropertyImageRepository propertyImageRepository,
        IPropertyTraceRepository propertyTraceRepository,
        IImageService imageService)
    {
        _propertyRepository = propertyRepository;
        _ownerRepository = ownerRepository;
        _propertyImageRepository = propertyImageRepository;
        _propertyTraceRepository = propertyTraceRepository;
        _imageService = imageService;
    }

    public async Task<IEnumerable<Property>> GetAsync(
        string? name,
        string? address,
        decimal? minPrice,
        decimal? maxPrice)
    {
        return await _propertyRepository.GetAsync(name, address, minPrice, maxPrice);
    }

    public async Task<PropertyWithOwnerDto?> GetByIdAsync(string id)
    {
        var property = await _propertyRepository.GetByIdAsync(id);
        if (property == null) return null;

        var owner = await _ownerRepository.GetByIdAsync(property.IdOwner);
        return new PropertyWithOwnerDto
        {
            Property = property,
            Owner = owner
        };
    }

    public async Task<string> AddAsync(PropertyDto dto, string hostBase)
    {
        ValidateProperty(dto);

        var owner = await _ownerRepository.GetByIdAsync(dto.IdOwner);
        if (owner == null)
            throw new NotFoundException(nameof(AddAsync), $"No se encontró el propietario con ID {dto.IdOwner}");

        var property = new Property
        {
            IdOwner = dto.IdOwner,
            Name = dto.Name,
            Address = dto.Address,
            Price = dto.Price,
            Year = dto.Year
        };

        var propertyId = await _propertyRepository.AddAsync(property);

        var imageUrl = await _imageService.UploadAsync(dto.Image, dto.FileName, hostBase);
        await _propertyImageRepository.AddImageAsync(propertyId, new PropertyImage
        {
            File = imageUrl,
            Enabled = true
        });

        return propertyId;
    }

    public async Task UpdateAsync(string propertyId, PropertyUpdateDto dto)
    {
        var existing = await _propertyRepository.GetByIdAsync(propertyId);
        if (existing == null)
            throw new NotFoundException(nameof(UpdateAsync), $"No se encontró la propiedad con ID {propertyId}");

        var propertyWithSameAddress = await _propertyRepository.GetByAddressAsync(dto.Property.Address);
        if (propertyWithSameAddress != null && propertyWithSameAddress.IdProperty != propertyId)
            throw new ConflictException("Ya existe otra propiedad con esa dirección.");

        existing.Name = dto.Property.Name;
        existing.Address = dto.Property.Address;
        existing.Price = dto.Property.Price;
        existing.Year = dto.Property.Year;

        await _propertyRepository.UpdateAsync(existing);

        if (dto.IsSold)
        {
            await _propertyTraceRepository.AddAsync(propertyId, dto.Trace);
        }
    }

    private void ValidateProperty(PropertyDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("El nombre de la propiedad es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Address))
            throw new ValidationException("La dirección es obligatoria.");

        if (dto.Price <= 0)
            throw new ValidationException("El precio debe ser mayor a 0.");

        if (dto.Year <= 0)
            throw new ValidationException("El año debe ser válido.");
    }
}