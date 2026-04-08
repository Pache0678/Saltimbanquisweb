using HopGalaxy.Api.Models;
using HopGalaxy.Api.Services;
using HopGalaxy.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Google.Apis.Auth;
using System.Text.Json;

namespace HopGalaxy.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/auth");

        group.MapPost("/login", async ([FromBody] LoginRequest request, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var normalizedEmail = request.Email?.ToLowerInvariant() ?? "";
            var user = await mongo.Users!.Find(u => u.Email == normalizedEmail && u.Password == request.Password).FirstOrDefaultAsync();
            if (user != null)
            {
                return Results.Ok(new { success = true, user = new { email = user.Email, nombre = user.Nombre } });
            }
            return Results.BadRequest(new { error = true, message = "Credenciales inválidas" });
        });

        group.MapPost("/google", async ([FromBody] JsonElement body, MongoDbService mongo, IConfiguration config) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);

            try 
            {
                var idToken = body.GetProperty("idToken").GetString();
                var clientId = config["Authentication:Google:ClientId"];
                
                if (string.IsNullOrEmpty(idToken))
                    return Results.BadRequest(new { error = true, message = "Token no proporcionado" });

                var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { clientId }
                });

                var normalizedEmail = payload.Email?.ToLowerInvariant() ?? "";
                var user = await mongo.Users!.Find(u => u.Email == normalizedEmail).FirstOrDefaultAsync();
                
                if (user == null)
                {
                    user = new User 
                    {
                        Email = normalizedEmail,
                        Nombre = payload.GivenName,
                        Apellidos = payload.FamilyName,
                        Password = Guid.NewGuid().ToString(),
                        Telefono = "",
                        FechaNacimiento = "",
                        CentroFavorito = ""
                    };
                    await mongo.Users!.InsertOneAsync(user);
                }

                return Results.Ok(new { success = true, user = new { email = user.Email, nombre = user.Nombre } });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { error = true, message = "Token inválido: " + ex.Message });
            }
        });

        group.MapGet("/profile/{*email}", async (string email, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var normalizedEmail = email?.ToLowerInvariant() ?? "";
            var user = await mongo.Users!.Find(u => u.Email == normalizedEmail).FirstOrDefaultAsync();
            if (user != null)
            {
                return Results.Ok(user);
            }
            return Results.NotFound(new { error = true, message = "Usuario no encontrado" });
        });

        group.MapPost("/profile", async ([FromBody] User updatedUser, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var update = Builders<User>.Update
                .Set(u => u.Nombre, updatedUser.Nombre)
                .Set(u => u.Apellidos, updatedUser.Apellidos)
                .Set(u => u.Telefono, updatedUser.Telefono)
                .Set(u => u.CentroFavorito, updatedUser.CentroFavorito);
            var normalizedEmail = updatedUser.Email?.ToLowerInvariant() ?? "";
            await mongo.Users!.UpdateOneAsync(u => u.Email == normalizedEmail, update);
            return Results.Ok(new { success = true });
        });

        group.MapPost("/register", async ([FromBody] RegisterRequest request, MongoDbService mongo) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var normalizedEmail = request.Email?.ToLowerInvariant() ?? "";
            var exists = await mongo.Users!.Find(u => u.Email == normalizedEmail).AnyAsync();
            if (exists)
            {
                return Results.BadRequest(new { error = true, message = "el usuario ya existe" });
            }
            await mongo.Users!.InsertOneAsync(new User 
            { 
                Email = normalizedEmail, 
                Password = request.Password,
                Nombre = request.Nombre,
                Apellidos = request.Apellidos,
                Telefono = request.Telefono,
                FechaNacimiento = request.FechaNacimiento,
                CentroFavorito = request.CentroFavorito
            });
            return Results.Ok(new { success = true });
        });

        group.MapPost("/request-password-reset", async ([FromBody] ResetRequest request, MongoDbService mongo, IEmailService mailer, IConfiguration config) =>
        {
            if (!mongo.IsConnected)
                return Results.Json(new { error = true, message = "MongoDB no disponible" }, statusCode: 503);
            var normalizedEmail = request.Email?.ToLowerInvariant() ?? "";
            var user = await mongo.Users!.Find(u => u.Email == normalizedEmail).FirstOrDefaultAsync();
            if (user != null)
            {
                var resetUrl = $"{config["App:FrontendUrl"]}/cambiar-password?token=mock_token";
                await mailer.SendPasswordResetAsync(normalizedEmail, resetUrl);
                return Results.Ok(new { success = true, message = "Email enviado" });
            }
            return Results.BadRequest(new { error = true, message = "Usuario no encontrado" });
        });
    }
}
