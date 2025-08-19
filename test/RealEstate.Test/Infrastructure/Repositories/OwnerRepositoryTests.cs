using MongoDB.Driver;
using Moq;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;
using RealEstate.Infrastructure.Repositories;

namespace RealEstate.Test.Infrastructure.Repositories;

[TestFixture]
public class OwnerRepositoryTests
{
    private Mock<IMongoContext> _mongoContextMock = null!;
    private Mock<IMongoCollection<Owner>> _collectionMock = null!;
    private OwnerRepository _ownerRepository = null!;

    [SetUp]
    public void Setup()
    {
        _mongoContextMock = new Mock<IMongoContext>();
        _collectionMock = new Mock<IMongoCollection<Owner>>();

        // Configurar el mock para devolver la colección mockeada
        _mongoContextMock.Setup(x => x.GetCollection<Owner>("owners"))
            .Returns(_collectionMock.Object);

        _ownerRepository = new OwnerRepository(_mongoContextMock.Object);
    }

    [Test]
    public async Task AddAsync_Should_InsertOwnerAndReturnId()
    {
        // Arrange
        var owner = new Owner
        {
            IdOwner = "owner123",
            Name = "John Doe",
            Address = "123 Main St",
            Photo = "photo.jpg",
            Birthday = DateTime.Now
        };

        _collectionMock.Setup(x => x.InsertOneAsync(
            owner,
            null,
            default))
            .Returns(Task.CompletedTask)
            .Verifiable();

        // Act
        var result = await _ownerRepository.AddAsync(owner);

        // Assert
        Assert.That(result, Is.EqualTo(owner.IdOwner));
        _collectionMock.Verify(x => x.InsertOneAsync(
            owner,
            null,
            default), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_Should_ReturnNull_WhenOwnerDoesNotExist()
    {
        // Arrange
        var ownerId = "nonexistent";

        var asyncCursor = new Mock<IAsyncCursor<Owner>>();
        asyncCursor.SetupSequence(_ => _.MoveNextAsync(default))
            .ReturnsAsync(false);

        _collectionMock.Setup(x => x.FindAsync(
                It.IsAny<FilterDefinition<Owner>>(),
                It.IsAny<FindOptions<Owner, Owner>>(),
                default))
            .ReturnsAsync(asyncCursor.Object);

        // Act
        var result = await _ownerRepository.GetByIdAsync(ownerId);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Constructor_Should_InitializeWithCorrectCollectionName()
    {
        // Arrange & Act en el Setup

        // Assert
        _mongoContextMock.Verify(x => x.GetCollection<Owner>("owners"), Times.Once);
    }
}