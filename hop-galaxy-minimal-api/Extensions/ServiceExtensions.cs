using HopGalaxy.Api.Services;
using System.Text.Json;

namespace HopGalaxy.Api.Extensions;

public static class ServiceExtensions
{
    public static void AddProjectServices(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        // Configure JSON options for camelCase
        services.ConfigureHttpJsonOptions(options => {
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

        services.AddSingleton<MongoDbService>();
        services.AddSingleton<StorageService>();
        services.AddSingleton<MigrationService>();
        services.AddSingleton<IEmailService, EmailService>();
        services.AddSingleton<GSBaseService>();
    }

    public static void AddProjectCors(this IServiceCollection services, IConfiguration config)
    {
        var frontendUrl = config["App:FrontendUrl"] ?? "http://localhost:4200";
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(frontendUrl, "http://localhost:4201")
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });
    }
}
