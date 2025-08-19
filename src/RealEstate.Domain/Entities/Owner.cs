using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RealEstate.Domain.Entities;

[BsonIgnoreExtraElements]
public class Owner
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdOwner { get; set; }

    [Required]
    [BsonElement("name")]
    public string Name { get; set; }

    [Required]
    [BsonElement("address")]
    public string Address { get; set; }

    [BsonElement("photo")]
    public string Photo { get; set; }

    [BsonElement("birthday")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime Birthday { get; set; }
}