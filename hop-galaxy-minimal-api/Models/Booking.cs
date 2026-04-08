using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace HopGalaxy.Api.Models;

public class Booking
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userEmail")]
    [JsonPropertyName("userEmail")]
    public string UserEmail { get; set; } = string.Empty;

    [BsonElement("details")]
    [JsonPropertyName("details")]
    public BsonDocument Details { get; set; } = new();

    [BsonElement("centerSlug")]
    [JsonPropertyName("centerSlug")]
    public string CenterSlug { get; set; } = string.Empty;

    [BsonElement("bookingDate")]
    [JsonPropertyName("bookingDate")]
    public string BookingDate { get; set; } = string.Empty; // YYYY-MM-DD

    [BsonElement("bookingTime")]
    [JsonPropertyName("bookingTime")]
    public string BookingTime { get; set; } = string.Empty; // HH:mm

    [BsonElement("totalParticipants")]
    [JsonPropertyName("totalParticipants")]
    public int TotalParticipants { get; set; }

    [BsonElement("status")]
    public string Status { get; set; } = "active";

    [BsonElement("createdAt")]
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
