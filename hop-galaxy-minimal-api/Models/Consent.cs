using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace HopGalaxy.Api.Models;

public class Consent
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userEmail")]
    [JsonPropertyName("userEmail")]
    public string UserEmail { get; set; } = string.Empty;

    [BsonElement("signerName")]
    [JsonPropertyName("signerName")]
    public string SignerName { get; set; } = string.Empty;

    [BsonElement("participants")]
    [JsonPropertyName("participants")]
    public string Participants { get; set; } = string.Empty;

    [BsonElement("signedAt")]
    [JsonPropertyName("signedAt")]
    public DateTime SignedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("signature")]
    [JsonPropertyName("signature")]
    public string Signature { get; set; } = string.Empty;
}
