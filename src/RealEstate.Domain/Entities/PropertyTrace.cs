using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RealEstate.Domain.Entities;

[BsonIgnoreExtraElements]
public class PropertyTrace
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? IdPropertyTrace { get; set; }

    [Required]
    [BsonElement("dateSale")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime DateSale { get; set; } = DateTime.UtcNow;

    [Required]
    [BsonElement("name")]
    public string Name { get; set; }

    [BsonElement("value")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Value { get; set; }

    [BsonElement("tax")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Tax { get; set; }
}