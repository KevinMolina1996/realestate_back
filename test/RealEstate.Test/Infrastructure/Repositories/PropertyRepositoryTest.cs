using MongoDB.Bson;
using MongoDB.Driver;
using Moq;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;
using RealEstate.Infrastructure.Repositories;

namespace RealEstate.Test.Infrastructure.Repositories;

[TestFixture]
public class PropertyRepositoryTests
{
    private Mock<IMongoContext> _mongoContextMock = null!;
    private Mock<IMongoCollection<Property>> _collectionMock = null!;
    private PropertyRepository _repository = null!;
    private Mock<IAsyncCursor<Property>> _asyncCursorMock = null!;

    [SetUp]
    public void Setup()
    {
        _mongoContextMock = new Mock<IMongoContext>();
        _collectionMock = new Mock<IMongoCollection<Property>>();
        _asyncCursorMock = new Mock<IAsyncCursor<Property>>();

        _mongoContextMock.Setup(x => x.GetCollection<Property>("properties"))
            .Returns(_collectionMock.Object);

        _repository = new PropertyRepository(_mongoContextMock.Object);
    }

    [Test]
    public async Task GetByIdAsync_Should_ReturnCorrectProperty()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        var expectedProperty = new Property { IdProperty = id };

        _asyncCursorMock.SetupSequence(_ => _.MoveNextAsync(default))
            .ReturnsAsync(true)
            .ReturnsAsync(false);
        _asyncCursorMock.Setup(_ => _.Current)
            .Returns(new List<Property> { expectedProperty });

        _collectionMock.Setup(x => x.FindAsync(
                It.IsAny<FilterDefinition<Property>>(),
                It.IsAny<FindOptions<Property, Property>>(),
                default))
            .ReturnsAsync(_asyncCursorMock.Object);

        // Act
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.That(result, Is.EqualTo(expectedProperty));
    }

    [Test]
    public async Task GetByAddressAsync_Should_ReturnCorrectProperty()
    {
        // Arrange
        var address = "Calle Principal 123";
        var expectedProperty = new Property { Address = address };

        _asyncCursorMock.SetupSequence(_ => _.MoveNextAsync(default))
            .ReturnsAsync(true)
            .ReturnsAsync(false);
        _asyncCursorMock.Setup(_ => _.Current)
            .Returns(new List<Property> { expectedProperty });

        _collectionMock.Setup(x => x.FindAsync(
                It.IsAny<FilterDefinition<Property>>(),
                It.IsAny<FindOptions<Property, Property>>(),
                default))
            .ReturnsAsync(_asyncCursorMock.Object);

        // Act
        var result = await _repository.GetByAddressAsync(address);

        // Assert
        Assert.That(result, Is.EqualTo(expectedProperty));
    }

    [Test]
    public async Task AddAsync_Should_GenerateIdAndInsertProperty()
    {
        // Arrange
        var property = new Property { Name = "Nueva Propiedad" };
        var insertResult = new Mock<ReplaceOneResult>();

        _collectionMock.Setup(x => x.InsertOneAsync(
                property,
                It.IsAny<InsertOneOptions>(),
                default))
            .Returns(Task.CompletedTask)
            .Verifiable();

        // Act
        var result = await _repository.AddAsync(property);

        // Assert
        Assert.That(property.IdProperty, Is.Not.Null.And.Not.Empty);
        Assert.That(result, Is.EqualTo(property.IdProperty));
        Assert.That(ObjectId.TryParse(property.IdProperty, out _), Is.True);

        _collectionMock.Verify(x => x.InsertOneAsync(
            property,
            It.IsAny<InsertOneOptions>(),
            default), Times.Once);
    }

    [Test]
    public async Task AddAsync_Should_KeepExistingId()
    {
        // Arrange
        var existingId = ObjectId.GenerateNewId().ToString();
        var property = new Property { IdProperty = existingId };

        _collectionMock.Setup(x => x.InsertOneAsync(
                It.IsAny<Property>(),
                It.IsAny<InsertOneOptions>(),
                default))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _repository.AddAsync(property);

        // Assert
        Assert.That(result, Is.EqualTo(existingId));
    }

    [Test]
    public void Constructor_Should_InitializeWithCorrectCollection()
    {
        // Assert
        _mongoContextMock.Verify(x => x.GetCollection<Property>("properties"), Times.Once);
    }
}