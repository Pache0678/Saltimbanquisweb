using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace HopGalaxy.Api.Models;

public class Tarifa
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("category")]
    public string Category { get; set; } = string.Empty; // "juego", "cumple", "excursion"

    [BsonElement("who")]
    public string? Who { get; set; }

    [BsonElement("price")]
    public decimal Price { get; set; }

    [BsonElement("unit")]
    public string? Unit { get; set; } // "/hora", "/niño", etc.

    [BsonElement("note")]
    public string? Note { get; set; }

    [BsonElement("isFeatured")]
    [JsonPropertyName("isFeatured")]
    public bool IsFeatured { get; set; }

    [BsonElement("featuredTag")]
    [JsonPropertyName("featuredTag")]
    public string? FeaturedTag { get; set; }

    [BsonElement("minQuantity")]
    [JsonPropertyName("minQuantity")]
    public int MinQuantity { get; set; } = 1;

    [BsonElement("isPack")]
    [JsonPropertyName("isPack")]
    public bool IsPack { get; set; } = false;

    [BsonElement("image")]
    [JsonPropertyName("image")]
    public string? Image { get; set; }

    [BsonElement("basePeopleCount")]
    [JsonPropertyName("basePeopleCount")]
    public int BasePeopleCount { get; set; } = 0;

    [BsonElement("extraPrice")]
    [JsonPropertyName("extraPrice")]
    public decimal ExtraPrice { get; set; } = 0;
}
