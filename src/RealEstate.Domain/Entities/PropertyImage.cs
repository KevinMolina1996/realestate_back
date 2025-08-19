using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RealEstate.Domain.Entities;

[BsonIgnoreExtraElements]
public class PropertyImage
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? IdPropertyImage { get; set; }

    [BsonElement("file")]
    public string? File { get; set; }

    [BsonElement("enabled")]
    public bool Enabled { get; set; } = true;
}