using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RealEstate.Domain.Entities;

[BsonIgnoreExtraElements]
public class Property
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? IdProperty { get; set; }

    [Required]
    [BsonElement("name")]
    public string Name { get; set; }

    [Required]
    [BsonElement("address")]
    public string Address { get; set; }

    [BsonElement("price")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Price { get; set; }

    [Required]
    [BsonElement("codeInternal")]
    public string CodeInternal { get; set; } = GenerateInternalCode();

    [BsonElement("year")]
    public int Year { get; set; }

    [Required]
    [BsonElement("idOwner")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdOwner { get; set; }

    [BsonElement("image")]
    public PropertyImage Image { get; set; } = new();

    [BsonElement("traces")]
    public List<PropertyTrace> Traces { get; set; } = new();

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    private static string GenerateInternalCode()
    {
        return $"PROP-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";
    }
}