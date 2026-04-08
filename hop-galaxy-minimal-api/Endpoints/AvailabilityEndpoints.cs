using HopGalaxy.Api.Models;
using HopGalaxy.Api.Services;
using MongoDB.Driver;

namespace HopGalaxy.Api.Endpoints;

public static class AvailabilityEndpoints
{
    public static void MapAvailabilityEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/availability/{slug}/{date}", async (string slug, string date, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            // Get center capacity
            var center = await mongo.Centers!.Find(c => c.Slug == slug).FirstOrDefaultAsync();
            if (center == null) return Results.NotFound(new { message = "Centro no encontrado" });

            int capacity = center.DefaultCapacity > 0 ? center.DefaultCapacity : 50;

            // Get bookings for that day and center
            var bookings = await mongo.Bookings!.Find(b => b.CenterSlug == slug && b.BookingDate == date && b.Status == "active").ToListAsync();

            // Group by time
            var availability = bookings
                .GroupBy(b => b.BookingTime)
                .Select(g => new
                {
                    Time = g.Key,
                    Occupied = g.Sum(b => b.TotalParticipants),
                    Capacity = capacity,
                    IsFull = g.Sum(b => b.TotalParticipants) >= capacity
                })
                .ToList();

            return Results.Ok(new
            {
                Date = date,
                Center = center.Name,
                DefaultCapacity = capacity,
                Slots = availability
            });
        });
    }
}
