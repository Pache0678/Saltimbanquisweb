using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace HopGalaxy.Api.Models;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("email")]
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("password")]
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [BsonElement("nombre")]
    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [BsonElement("apellidos")]
    [JsonPropertyName("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [BsonElement("telefono")]
    [JsonPropertyName("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [BsonElement("fechaNacimiento")]
    [JsonPropertyName("fechaNacimiento")]
    public string FechaNacimiento { get; set; } = string.Empty;

    [BsonElement("centroFavorito")]
    [JsonPropertyName("centroFavorito")]
    public string CentroFavorito { get; set; } = string.Empty;
}
