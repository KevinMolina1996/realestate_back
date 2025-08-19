using AutoMapper;
using Moq;
using RealEstate.Application.Dtos;
using RealEstate.Application.Services;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Exceptions;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Test.Application.Services;

[TestFixture]
public class OwnerServiceTests
{
    private Mock<IOwnerRepository> _ownerRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private OwnerService _ownerService = null!;

    [SetUp]
    public void Setup()
    {
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        _mapperMock = new Mock<IMapper>();
        _ownerService = new OwnerService(_ownerRepositoryMock.Object, _mapperMock.Object);
    }

    [Test]
    public async Task AddAsync_Should_CallRepositoryAndReturnId()
    {
        // Arrange
        var dto = new OwnerDto { Name = "123", Address = "Kevin", Photo = "photo.jpg", Birthday = DateTime.Now };
        var entity = new Owner { Name = "123", Address = "Kevin", Photo = "photo.jpg", Birthday = DateTime.Now };

        _mapperMock.Setup(m => m.Map<Owner>(dto)).Returns(entity);
        _ownerRepositoryMock.Setup(r => r.AddAsync(entity)).ReturnsAsync("123");

        // Act
        var result = await _ownerService.AddAsync(dto);

        // Assert
        Assert.That(result, Is.EqualTo("123"));
        _ownerRepositoryMock.Verify(r => r.AddAsync(entity), Times.Once);
    }

    [Test]
    public void AddAsync_Should_ThrowConflictException_WhenOwnerAlreadyExists()
    {
        // Arrange
        var dto = new OwnerDto { Name = "123", Address = "Kevin", Photo = "photo.jpg", Birthday = DateTime.Now };
        var entity = new Owner { Name = "123", Address = "Kevin", Photo = "photo.jpg", Birthday = DateTime.Now };

        _mapperMock.Setup(m => m.Map<Owner>(dto)).Returns(entity);
        _ownerRepositoryMock.Setup(r => r.AddAsync(entity)).ThrowsAsync(new ConflictException("Owner already exists"));

        // Act & Assert
        Assert.ThrowsAsync<ConflictException>(async () => await _ownerService.AddAsync(dto));
    }

    [Test]
    public async Task GetByIdAsync_Should_ReturnNull_WhenOwnerDoesNotExist()
    {
        _ownerRepositoryMock.Setup(r => r.GetByIdAsync("123")).ReturnsAsync((Owner?)null);
        var result = await _ownerService.GetByIdAsync("123");
        Assert.That(result, Is.Null);
    }
}