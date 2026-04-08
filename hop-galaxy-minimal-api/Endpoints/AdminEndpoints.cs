using HopGalaxy.Api.Models;
using HopGalaxy.Api.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace HopGalaxy.Api.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/admin");

        // Tarifas
        group.MapPost("/tarifas", async ([FromBody] Tarifa t, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Tarifas!.InsertOneAsync(t);
            return Results.Ok(new { success = true });
        });
        group.MapPut("/tarifas/{id}", async (string id, [FromBody] Tarifa t, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            t.Id = id;
            await mongo.Tarifas!.ReplaceOneAsync(x => x.Id == id, t);
            return Results.Ok(new { success = true });
        });
        group.MapDelete("/tarifas/{id}", async (string id, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Tarifas!.DeleteOneAsync(x => x.Id == id);
            return Results.Ok(new { success = true });
        });

        // Centers
        group.MapPost("/centers", async ([FromBody] Center c, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Centers!.InsertOneAsync(c);
            return Results.Ok(new { success = true });
        });
        group.MapPut("/centers/{id}", async (string id, [FromBody] Center c, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            c.Id = id;
            await mongo.Centers!.ReplaceOneAsync(x => x.Id == id, c);
            return Results.Ok(new { success = true });
        });
        group.MapDelete("/centers/{id}", async (string id, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Centers!.DeleteOneAsync(x => x.Id == id);
            return Results.Ok(new { success = true });
        });

        // FAQs
        group.MapPost("/faqs", async ([FromBody] Faq f, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Faqs!.InsertOneAsync(f);
            return Results.Ok(new { success = true });
        });
        group.MapPut("/faqs/{id}", async (string id, [FromBody] Faq f, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            f.Id = id;
            await mongo.Faqs!.ReplaceOneAsync(x => x.Id == id, f);
            return Results.Ok(new { success = true });
        });
        group.MapDelete("/faqs/{id}", async (string id, MongoDbService mongo) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            await mongo.Faqs!.DeleteOneAsync(x => x.Id == id);
            return Results.Ok(new { success = true });
        });

        // Debug
        routes.MapGet("/api/debug/all-bookings", async (MongoDbService mongo) => {
            var bookings = await mongo.Bookings!.Find(_ => true).ToListAsync();
            return Results.Ok(bookings.Select(b => new { id = b.Id, userEmail = b.UserEmail, createdAt = b.CreatedAt }));
        });
    }
}
