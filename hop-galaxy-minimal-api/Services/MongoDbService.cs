using MongoDB.Driver;
using HopGalaxy.Api.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
namespace HopGalaxy.Api.Services;

public class MongoDbService
{
    private readonly IMongoDatabase? _database;
    private readonly ILogger<MongoDbService> _logger;
    private bool _isConnected = false;

    public MongoDbService(IConfiguration config, ILogger<MongoDbService> logger)
    {
        _logger = logger;
        var connectionString = config.GetConnectionString("MongoDb") ?? "mongodb://localhost:27017";
        var databaseName = config["DatabaseName"] ?? "HopGalaxy";

        try
        {
            var settings = MongoClientSettings.FromConnectionString(connectionString);
            settings.ConnectTimeout = TimeSpan.FromSeconds(5);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);

            var client = new MongoClient(settings);
            _database = client.GetDatabase(databaseName);

            // Test connection
            var command = new BsonDocument("ping", 1);
            _database.RunCommandAsync<BsonDocument>(command)
                     .Wait(TimeSpan.FromSeconds(5));

            _isConnected = true;
            _logger.LogInformation("Successfully connected to MongoDB at {ConnectionString}", connectionString);
        }
        catch (TimeoutException ex)
        {
            _logger.LogWarning(ex, "Failed to connect to MongoDB at {ConnectionString}. Using fallback mode.", connectionString);
            _isConnected = false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error initializing MongoDB connection. Using fallback mode.");
            _isConnected = false;
        }
    }

    public bool IsConnected => _isConnected;

    public IMongoCollection<User>? Users => _database?.GetCollection<User>("Users");
    public IMongoCollection<Booking>? Bookings => _database?.GetCollection<Booking>("Bookings");
    public IMongoCollection<Consent>? Consents => _database?.GetCollection<Consent>("Consents");
    public IMongoCollection<Center>? Centers => _database?.GetCollection<Center>("Centers");
    public IMongoCollection<Service>? Services => _database?.GetCollection<Service>("Services");
    public IMongoCollection<Tarifa>? Tarifas => _database?.GetCollection<Tarifa>("Tarifas");
    public IMongoCollection<Faq>? Faqs => _database?.GetCollection<Faq>("Faqs");
}
