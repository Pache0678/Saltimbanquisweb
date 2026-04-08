using HopGalaxy.Api.Services;
using HopGalaxy.Api.Extensions;
using HopGalaxy.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services using extension method
builder.Services.AddProjectServices();
builder.Services.AddProjectCors(builder.Configuration);

var app = builder.Build();

// Migrate data on startup
try
{
    using (var scope = app.Services.CreateScope())
    {
        var migration = scope.ServiceProvider.GetRequiredService<MigrationService>();
        await migration.MigrateAsync();
    }
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogWarning(ex, "Migration failed. MongoDB may not be available. Continuing without migration.");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// API Endpoints using modular mapping
app.MapAuthEndpoints();
app.MapBookingEndpoints();
app.MapConsentEndpoints();
app.MapPublicEndpoints();
app.MapAdminEndpoints();
app.MapAvailabilityEndpoints();

app.Run();
