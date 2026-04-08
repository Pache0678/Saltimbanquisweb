using HopGalaxy.Api.Models;
using HopGalaxy.Api.Services;
using HopGalaxy.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

using Microsoft.Extensions.Caching.Memory;

namespace HopGalaxy.Api.Endpoints;

public static class PublicEndpoints
{
    private const string CentersCacheKey = "AllCenters";
    private const string TarifasCacheKey = "AllTarifas";
    private const string FaqsCacheKey = "AllFaqs";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public static void MapPublicEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api");

        group.MapGet("/centers", async (MongoDbService mongo, IMemoryCache cache) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            if (!cache.TryGetValue(CentersCacheKey, out List<Center>? centers))
            {
                centers = await mongo.Centers!.Find(_ => true).ToListAsync();
                cache.Set(CentersCacheKey, centers, CacheDuration);
            }
            return Results.Ok(centers);
        });

        group.MapGet("/centers/{slug}", async (string slug, MongoDbService mongo, IMemoryCache cache) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            string key = $"Center_{slug}";
            if (!cache.TryGetValue(key, out Center? center))
            {
                center = await mongo.Centers!.Find(c => c.Slug == slug).FirstOrDefaultAsync();
                if (center != null) cache.Set(key, center, CacheDuration);
            }
            return center is not null ? Results.Ok(center) : Results.NotFound();
        });

        group.MapGet("/tarifas", async (MongoDbService mongo, IMemoryCache cache) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            if (!cache.TryGetValue(TarifasCacheKey, out List<Tarifa>? tarifas))
            {
                tarifas = await mongo.Tarifas!.Find(_ => true).ToListAsync();
                cache.Set(TarifasCacheKey, tarifas, CacheDuration);
            }
            return Results.Ok(tarifas);
        });

        group.MapGet("/tarifas/{category}", async (string category, MongoDbService mongo, IMemoryCache cache) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            string key = $"Tarifas_{category}";
            if (!cache.TryGetValue(key, out List<Tarifa>? tarifas))
            {
                tarifas = await mongo.Tarifas!.Find(t => t.Category == category).ToListAsync();
                cache.Set(key, tarifas, CacheDuration);
            }
            return Results.Ok(tarifas);
        });

        group.MapGet("/faqs", async (MongoDbService mongo, IMemoryCache cache) => {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            if (!cache.TryGetValue(FaqsCacheKey, out List<Faq>? faqs))
            {
                faqs = await mongo.Faqs!.Find(_ => true).SortBy(f => f.Order).ToListAsync();
                cache.Set(FaqsCacheKey, faqs, CacheDuration);
            }
            return Results.Ok(faqs);
        });

        group.MapPost("/contact", async ([FromBody] ContactFormRequest request, IEmailService mailer) =>
        {
            try
            {
                var sent = await mailer.SendContactEmailAsync(request.Name, request.Email, request.Center, request.Message);
                return sent ? Results.Ok(new { success = true }) : Results.Json(new { error = true, message = "No se pudo enviar el correo" }, statusCode: 500);
            }
            catch (Exception)
            {
                return Results.Json(new { error = true, message = "Error en el servidor" }, statusCode: 500);
            }
        });
    }
}
