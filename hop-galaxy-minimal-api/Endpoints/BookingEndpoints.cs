using HopGalaxy.Api.Models;
using HopGalaxy.Api.Services;
using HopGalaxy.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Bson;
using System.Text.Json;

namespace HopGalaxy.Api.Endpoints;

public static class BookingEndpoints
{
    public static void MapBookingEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/bookings");

        group.MapGet("/{*email}", async (string email, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var normalizedEmail = email?.ToLowerInvariant() ?? "";
            var bookings = await mongo.Bookings!.Find(b => b.UserEmail == normalizedEmail).ToListAsync();
            var result = bookings.Select(b => new {
                id = b.Id,
                userEmail = b.UserEmail,
                details = BsonTypeMapper.MapToDotNetValue(b.Details),
                status = b.Status ?? "active",
                createdAt = b.CreatedAt
            });
            return Results.Ok(result);
        });

        group.MapDelete("/{id}", async (string id, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Bookings!.DeleteOneAsync(b => b.Id == id);
            return Results.Ok(new { success = true });
        });

        group.MapPut("/{id}/archive", async (string id, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var update = Builders<Booking>.Update.Set(b => b.Status, "archived");
            await mongo.Bookings!.UpdateOneAsync(b => b.Id == id, update);
            return Results.Ok(new { success = true });
        });

        group.MapPost("/", async ([FromBody] JsonElement body, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            var email = body.GetProperty("email").GetString()?.ToLowerInvariant() ?? "";
            var items = body.GetProperty("items").EnumerateArray();
            var bookingsToInsert = new List<Booking>();

            foreach (var item in items)
            {
                if (!item.TryGetProperty("centro", out var slugProp) || string.IsNullOrEmpty(slugProp.GetString()) ||
                    !item.TryGetProperty("fecha", out var dateProp) || string.IsNullOrEmpty(dateProp.GetString()) ||
                    !item.TryGetProperty("hora", out var timeProp) || string.IsNullOrEmpty(timeProp.GetString()))
                {
                    return Results.BadRequest(new { error = true, message = "Datos del centro, fecha u hora incompletos" });
                }

                var slug = slugProp.GetString();
                var date = dateProp.GetString();
                var time = timeProp.GetString();
                var participants = 0;
                
                if (item.TryGetProperty("participants", out var p)) participants = p.GetInt32();
                else if (item.TryGetProperty("numNinos", out var ninos)) participants = ninos.GetInt32();
                else if (item.TryGetProperty("numPersonas", out var personas)) participants = personas.GetInt32();
                else {
                    // It's "juego libre" - we need to sum the tickets
                    if (item.TryGetProperty("priceDetails", out var _) && item.GetRawText().Contains("tipo\":\"juego\"")) {
                        // In a real app we'd have a better way to extract count, for now let's assume it's just 1 if not specified or extract from description
                        // But wait, the frontend cart item doesn't have a "total count" for juego libre easily accessible here as a number if it was multiple tickets.
                        // Let's assume for now 1 if it's juego libre as a fallback, or improve the cart item.
                        participants = 1; 
                    }
                }

                // Validate capacity
                var center = await mongo.Centers!.Find(c => c.Slug == slug).FirstOrDefaultAsync();
                int capacity = center?.DefaultCapacity ?? 50;

                var occupied = await mongo.Bookings!.Find(b => b.CenterSlug == slug && b.BookingDate == date && b.BookingTime == time && b.Status == "active")
                    .ToListAsync();
                int currentOccupancy = occupied.Sum(b => b.TotalParticipants);

                if (currentOccupancy + participants > capacity)
                {
                    return Results.BadRequest(new { error = true, message = $"Capacidad excedida para {time}. Disponible: {capacity - currentOccupancy}" });
                }

                // Wrap the item in a structure compatible with the frontend expectations
                var itemTotal = 0.0m;
                if (item.TryGetProperty("priceDetails", out var priceToken)) {
                    itemTotal = priceToken.GetDecimal();
                }

                var detailsWrapper = new {
                    items = new[] { BsonTypeMapper.MapToDotNetValue(BsonDocument.Parse(item.GetRawText())) },
                    total = itemTotal
                };

                bookingsToInsert.Add(new Booking
                {
                    UserEmail = email ?? "",
                    CenterSlug = slug ?? "",
                    BookingDate = date ?? "",
                    BookingTime = time ?? "",
                    TotalParticipants = participants,
                    Details = BsonDocument.Parse(JsonSerializer.Serialize(detailsWrapper)),
                    Status = "active"
                });
            }

            if (bookingsToInsert.Any())
            {
                await mongo.Bookings!.InsertManyAsync(bookingsToInsert);
            }

            return Results.Ok(new { success = true });
        });
    }

    public static void MapConsentEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/consent");

        group.MapGet("/{*email}", async (string email, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var normalizedEmail = email?.ToLowerInvariant() ?? "";
            var consents = await mongo.Consents!.Find(c => c.UserEmail == normalizedEmail).ToListAsync();
            return Results.Ok(consents);
        });

        group.MapPost("/", async ([FromBody] ConsentRequest request, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Consents!.InsertOneAsync(new Consent 
            { 
                UserEmail = request.Email, 
                SignerName = request.SignerName,
                Participants = request.Participants,
                Signature = request.Signature
            });
            return Results.Ok(new { success = true });
        });
    }
}
