using System.Text.Json;
using System.Text.Json.Serialization;
using HopGalaxy.Api.Models;

namespace HopGalaxy.Api.Services;

public class StorageService
{
    private readonly string _filePath;
    private readonly ILogger<StorageService> _logger;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    public StorageService(IConfiguration config, ILogger<StorageService> logger)
    {
        _filePath = Path.Combine(Directory.GetCurrentDirectory(), "data.json");
        _logger = logger;

        // Ensure file exists
        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, JsonSerializer.Serialize(new AppData()));
        }
    }

    private async Task<AppData> ReadDataInternalAsync()
    {
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<AppData>(json) ?? new AppData();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading data from {FilePath}", _filePath);
            return new AppData();
        }
    }

    private async Task WriteDataInternalAsync(AppData data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error writing data to {FilePath}", _filePath);
        }
    }

    public async Task<T> GetDataAsync<T>(Func<AppData, T> selector)
    {
        await _semaphore.WaitAsync();
        try
        {
            var data = await ReadDataInternalAsync();
            return selector(data);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task UpdateDataAsync(Action<AppData> updateAction)
    {
        await _semaphore.WaitAsync();
        try
        {
            var data = await ReadDataInternalAsync();
            updateAction(data);
            await WriteDataInternalAsync(data);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}

public class AppData
{
    [JsonPropertyName("users")]
    public List<User> Users { get; set; } = new();

    [JsonPropertyName("bookings")]
    public List<BookingJson> Bookings { get; set; } = new();

    [JsonPropertyName("consents")]
    public List<Consent> Consents { get; set; } = new();
}

// Special class for JSON bookings because they use JsonElement instead of BsonDocument
public class BookingJson
{
    [JsonPropertyName("userEmail")]
    public string UserEmail { get; set; } = string.Empty;

    [JsonPropertyName("details")]
    public JsonElement Details { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
