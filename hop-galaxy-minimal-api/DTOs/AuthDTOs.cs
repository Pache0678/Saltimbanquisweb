using System.Text.Json.Serialization;
using System.Text.Json;

namespace HopGalaxy.Api.DTOs;

public class LoginRequest {
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest {
    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
    [JsonPropertyName("apellidos")]
    public string Apellidos { get; set; } = string.Empty;
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    [JsonPropertyName("telefono")]
    public string Telefono { get; set; } = string.Empty;
    [JsonPropertyName("fechaNacimiento")]
    public string FechaNacimiento { get; set; } = string.Empty;
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
    [JsonPropertyName("centroFavorito")]
    public string CentroFavorito { get; set; } = string.Empty;
}

public class ResetRequest {
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}

public class BookingRequest {
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    [JsonPropertyName("details")]
    public JsonElement Details { get; set; }
}

public class ConsentRequest {
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    [JsonPropertyName("signerName")]
    public string SignerName { get; set; } = string.Empty;
    [JsonPropertyName("participants")]
    public string Participants { get; set; } = string.Empty;
    [JsonPropertyName("signature")]
    public string Signature { get; set; } = string.Empty;
}

public class ContactFormRequest {
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    [JsonPropertyName("center")]
    public string Center { get; set; } = string.Empty;
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
