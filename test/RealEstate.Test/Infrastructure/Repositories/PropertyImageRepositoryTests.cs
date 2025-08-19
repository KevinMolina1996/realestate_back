using MongoDB.Driver;
using Moq;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;
using RealEstate.Infrastructure.Repositories;

namespace RealEstate.Test.Infrastructure.Repositories;

[TestFixture]
public class PropertyImageRepositoryTests
{
    private Mock<IMongoContext> _mongoContextMock = null!;
    private Mock<IMongoCollection<Property>> _collectionMock = null!;
    private PropertyImageRepository _repository = null!;

    [SetUp]
    public void Setup()
    {
        _mongoContextMock = new Mock<IMongoContext>();
        _collectionMock = new Mock<IMongoCollection<Property>>();

        _mongoContextMock.Setup(x => x.GetCollection<Property>("properties"))
            .Returns(_collectionMock.Object);

        _repository = new PropertyImageRepository(_mongoContextMock.Object);
    }

    [Test]
    public async Task UpdateImageStatusAsync_Should_NotThrowWhenNoMatches()
    {
        // Arrange
        var propertyId = "prop123";
        var imageId = "img456";
        var enabled = true;

        var updateResult = new UpdateResult.Acknowledged(0, 0, null);

        _collectionMock.Setup(x => x.UpdateOneAsync(
            It.IsAny<FilterDefinition<Property>>(),
            It.IsAny<UpdateDefinition<Property>>(),
            It.IsAny<UpdateOptions>(),
            default))
            .ReturnsAsync(updateResult);

        // Act
        await _repository.UpdateImageStatusAsync(propertyId, imageId, enabled);

        // Assert - No debería lanzar excepción
        _collectionMock.VerifyAll();
    }

    [Test]
    public void Constructor_Should_InitializeWithCorrectCollectionName()
    {
        // Arrange & Act en el Setup

        // Assert
        _mongoContextMock.Verify(x => x.GetCollection<Property>("properties"), Times.Once);
    }
}