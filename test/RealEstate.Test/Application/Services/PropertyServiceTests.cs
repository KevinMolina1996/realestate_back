using AutoFixture;
using Moq;
using RealEstate.Application.Dtos;
using RealEstate.Application.Interfaces;
using RealEstate.Application.Services;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Exceptions;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Test.Application.Services;

[TestFixture]
public class PropertyServiceTests
{
    private Mock<IPropertyRepository> _propertyRepositoryMock = null!;
    private Mock<IOwnerRepository> _ownerRepositoryMock = null!;
    private Mock<IPropertyImageRepository> _propertyImageRepositoryMock = null!;
    private Mock<IPropertyTraceRepository> _propertyTraceRepositoryMock = null!;
    private Mock<IImageService> _imageServiceMock = null!;
    private PropertyService _propertyService = null!;
    private Fixture _fixture = null!;

    [SetUp]
    public void Setup()
    {
        _propertyRepositoryMock = new Mock<IPropertyRepository>();
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        _propertyImageRepositoryMock = new Mock<IPropertyImageRepository>();
        _propertyTraceRepositoryMock = new Mock<IPropertyTraceRepository>();
        _imageServiceMock = new Mock<IImageService>();
        _propertyService = new PropertyService(
            _propertyRepositoryMock.Object,
            _ownerRepositoryMock.Object,
            _propertyImageRepositoryMock.Object,
            _propertyTraceRepositoryMock.Object,
            _imageServiceMock.Object);
        _fixture = new Fixture();
    }

    [Test]
    public async Task GetAsync_Should_CallRepositoryWithCorrectParameters()
    {
        // Arrange
        var name = "Test Property";
        var address = "123 Main St";
        var minPrice = 100000m;
        var maxPrice = 500000m;
        var expectedProperties = _fixture.CreateMany<Property>().ToList();

        _propertyRepositoryMock.Setup(r => r.GetAsync(name, address, minPrice, maxPrice))
            .ReturnsAsync(expectedProperties);

        // Act
        var result = await _propertyService.GetAsync(name, address, minPrice, maxPrice);

        // Assert
        Assert.That(result, Is.EqualTo(expectedProperties));
        _propertyRepositoryMock.Verify(r => r.GetAsync(name, address, minPrice, maxPrice), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_Should_ReturnPropertyWithOwner()
    {
        // Arrange
        var propertyId = "prop123";
        var ownerId = "owner123";
        var property = _fixture.Build<Property>()
            .With(p => p.IdProperty, propertyId)
            .With(p => p.IdOwner, ownerId)
            .Create();
        var owner = _fixture.Build<Owner>()
            .With(o => o.IdOwner, ownerId)
            .Create();

        _propertyRepositoryMock.Setup(r => r.GetByIdAsync(propertyId))
            .ReturnsAsync(property);
        _ownerRepositoryMock.Setup(r => r.GetByIdAsync(ownerId))
            .ReturnsAsync(owner);

        // Act
        var result = await _propertyService.GetByIdAsync(propertyId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Property, Is.EqualTo(property));
        Assert.That(result!.Owner, Is.EqualTo(owner));
    }

    [Test]
    public async Task GetByIdAsync_Should_ReturnNull_WhenPropertyNotFound()
    {
        // Arrange
        var propertyId = "prop123";
        _propertyRepositoryMock.Setup(r => r.GetByIdAsync(propertyId))
            .ReturnsAsync((Property?)null);

        // Act
        var result = await _propertyService.GetByIdAsync(propertyId);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task AddAsync_Should_CreatePropertyAndUploadImage()
    {
        // Arrange
        var dto = _fixture.Create<PropertyDto>();
        var hostBase = "https://example.com";
        var propertyId = "prop123";
        var imageUrl = "https://example.com/images/prop123.jpg";
        var owner = _fixture.Create<Owner>();

        _ownerRepositoryMock.Setup(r => r.GetByIdAsync(dto.IdOwner))
            .ReturnsAsync(owner);
        _propertyRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Property>()))
            .ReturnsAsync(propertyId);
        _imageServiceMock.Setup(s => s.UploadAsync(dto.Image, dto.FileName, hostBase))
            .ReturnsAsync(imageUrl);

        // Act
        var result = await _propertyService.AddAsync(dto, hostBase);

        // Assert
        Assert.That(result, Is.EqualTo(propertyId));
        _propertyRepositoryMock.Verify(r => r.AddAsync(It.Is<Property>(p =>
            p.IdOwner == dto.IdOwner &&
            p.Name == dto.Name &&
            p.Address == dto.Address &&
            p.Price == dto.Price &&
            p.Year == dto.Year)), Times.Once);
        _imageServiceMock.Verify(s => s.UploadAsync(dto.Image, dto.FileName, hostBase), Times.Once);
        _propertyImageRepositoryMock.Verify(r => r.AddImageAsync(propertyId, It.Is<PropertyImage>(i =>
            i.File == imageUrl && i.Enabled)), Times.Once);
    }

    [Test]
    public void AddAsync_Should_ThrowNotFoundException_WhenOwnerNotFound()
    {
        // Arrange
        var dto = _fixture.Create<PropertyDto>();
        var hostBase = "https://example.com";

        _ownerRepositoryMock.Setup(r => r.GetByIdAsync(dto.IdOwner))
            .ReturnsAsync((Owner?)null);

        // Act & Assert
        var ex = Assert.ThrowsAsync<NotFoundException>(async () =>
            await _propertyService.AddAsync(dto, hostBase));
        Assert.That(ex!.Message, Does.Contain($"No se encontró el propietario con ID {dto.IdOwner}"));
    }

    [Test]
    public void AddAsync_Should_ThrowValidationException_WhenNameIsEmpty()
    {
        // Arrange
        var dto = _fixture.Build<PropertyDto>()
            .With(p => p.Name, "")
            .Create();
        var hostBase = "https://example.com";
        var owner = _fixture.Create<Owner>();

        _ownerRepositoryMock.Setup(r => r.GetByIdAsync(dto.IdOwner))
            .ReturnsAsync(owner);

        // Act & Assert
        var ex = Assert.ThrowsAsync<ValidationException>(async () =>
            await _propertyService.AddAsync(dto, hostBase));
        Assert.That(ex!.Message, Is.EqualTo("El nombre de la propiedad es obligatorio."));
    }

    [Test]
    public async Task UpdateAsync_Should_UpdateProperty()
    {
        // Arrange
        var propertyId = "prop123";
        var existingProperty = _fixture.Build<Property>()
            .With(p => p.IdProperty, propertyId)
            .Create();
        var dto = _fixture.Create<PropertyUpdateDto>();

        _propertyRepositoryMock.Setup(r => r.GetByIdAsync(propertyId))
            .ReturnsAsync(existingProperty);
        _propertyRepositoryMock.Setup(r => r.GetByAddressAsync(dto.Property.Address))
            .ReturnsAsync((Property?)null);

        // Act
        await _propertyService.UpdateAsync(propertyId, dto);

        // Assert
        _propertyRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Property>(p =>
            p.IdProperty == propertyId &&
            p.Name == dto.Property.Name &&
            p.Address == dto.Property.Address &&
            p.Price == dto.Property.Price &&
            p.Year == dto.Property.Year)), Times.Once);
    }

    [Test]
    public void UpdateAsync_Should_ThrowNotFoundException_WhenPropertyNotFound()
    {
        // Arrange
        var propertyId = "prop123";
        var dto = _fixture.Create<PropertyUpdateDto>();

        _propertyRepositoryMock.Setup(r => r.GetByIdAsync(propertyId))
            .ReturnsAsync((Property?)null);

        // Act & Assert
        var ex = Assert.ThrowsAsync<NotFoundException>(async () =>
            await _propertyService.UpdateAsync(propertyId, dto));
        Assert.That(ex!.Message, Does.Contain($"No se encontró la propiedad con ID {propertyId}"));
    }

    [Test]
    public void UpdateAsync_Should_ThrowConflictException_WhenAddressExists()
    {
        // Arrange
        var propertyId = "prop123";
        var existingProperty = _fixture.Build<Property>()
            .With(p => p.IdProperty, propertyId)
            .Create();
        var dto = _fixture.Create<PropertyUpdateDto>();
        var conflictingProperty = _fixture.Build<Property>()
            .With(p => p.IdProperty, "prop456")
            .Create();

        _propertyRepositoryMock.Setup(r => r.GetByIdAsync(propertyId))
            .ReturnsAsync(existingProperty);
        _propertyRepositoryMock.Setup(r => r.GetByAddressAsync(dto.Property.Address))
            .ReturnsAsync(conflictingProperty);

        // Act & Assert
        var ex = Assert.ThrowsAsync<ConflictException>(async () =>
            await _propertyService.UpdateAsync(propertyId, dto));
        Assert.That(ex!.Message, Is.EqualTo("Ya existe otra propiedad con esa dirección."));
    }

    [Test]
    public async Task UpdateAsync_Should_AddTrace_WhenPropertyIsSold()
    {
        // Arrange
        var propertyId = "prop123";
        var existingProperty = _fixture.Build<Property>()
            .With(p => p.IdProperty, propertyId)
            .Create();
        var dto = _fixture.Build<PropertyUpdateDto>()
            .With(p => p.IsSold, true)
            .Create();

        _propertyRepositoryMock.Setup(r => r.GetByIdAsync(propertyId))
            .ReturnsAsync(existingProperty);
        _propertyRepositoryMock.Setup(r => r.GetByAddressAsync(dto.Property.Address))
            .ReturnsAsync((Property?)null);

        // Act
        await _propertyService.UpdateAsync(propertyId, dto);

        // Assert
        _propertyTraceRepositoryMock.Verify(r => r.AddAsync(propertyId, dto.Trace), Times.Once);
    }
}