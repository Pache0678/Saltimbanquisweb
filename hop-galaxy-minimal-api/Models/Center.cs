using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace HopGalaxy.Api.Models;

public class Center
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("slug")]
    public string Slug { get; set; } = string.Empty; // e.g., "barajas", "boadilla"

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("address")]
    public string Address { get; set; } = string.Empty;

    [BsonElement("phone")]
    public string Phone { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("instagram")]
    public string? Instagram { get; set; }

    [BsonElement("tiktok")]
    public string? Tiktok { get; set; }

    [BsonElement("defaultCapacity")]
    [JsonPropertyName("defaultCapacity")]
    public int DefaultCapacity { get; set; } = 50; // Default Capacity per hour

    [BsonElement("schedules")]
    public List<ScheduleRow> Schedules { get; set; } = new();
}

public class ScheduleRow
{
    [BsonElement("day")]
    public string Day { get; set; } = string.Empty;

    [BsonElement("hours")]
    public string Hours { get; set; } = string.Empty;
}
