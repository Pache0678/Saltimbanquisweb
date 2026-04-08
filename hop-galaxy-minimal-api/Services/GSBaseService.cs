using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace HopGalaxy.Api.Services;

public class GSBaseService
{
    private readonly IConfiguration _config;
    private readonly ILogger<GSBaseService> _logger;

    public GSBaseService(IConfiguration config, ILogger<GSBaseService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<JsonElement> SendCommandAsync(string command, object? payload = null)
    {
        var host = _config["GSBase:Host"] ?? "127.0.0.1";
        var port = int.Parse(_config["GSBase:Port"] ?? "8888");
        var timeout = int.Parse(_config["GSBase:Timeout"] ?? "30");
        var authToken = _config["GSBase:AuthToken"];

        try
        {
            using var client = new TcpClient();
            var connectTask = client.ConnectAsync(host, port);
            
            // Esperar a la conexión o al timeout
            var completedTask = await Task.WhenAny(connectTask, Task.Delay(TimeSpan.FromSeconds(timeout)));
            if (completedTask != connectTask)
            {
                throw new TimeoutException($"Timed out connecting to GSBase at {host}:{port}");
            }

            // Asegurar que la conexión se estableció sin errores
            await connectTask; 

            using var stream = client.GetStream();
            stream.ReadTimeout = timeout * 1000;
            stream.WriteTimeout = timeout * 1000;

            var requestData = JsonSerializer.Serialize(new
            {
                auth = authToken,
                command = command,
                @params = payload ?? new { }
            });

            var bytesToSend = Encoding.UTF8.GetBytes(requestData + "\n");
            await stream.WriteAsync(bytesToSend, 0, bytesToSend.Length);

            // Leer respuesta - GSBase suele cerrar la conexión al terminar o enviar un delimitador
            var buffer = new byte[4096];
            using var ms = new MemoryStream();
            
            // Leemos con un pequeño retraso para asegurar que los datos han llegado si no se cierra el stream
            int bytesRead;
            while (client.Connected && (bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                ms.Write(buffer, 0, bytesRead);
                if (stream.DataAvailable == false) break; // Si no hay más datos inmediatos, asumimos fin de respuesta
            }

            var responseJson = Encoding.UTF8.GetString(ms.ToArray());
            if (string.IsNullOrWhiteSpace(responseJson)) {
                return JsonDocument.Parse("{\"error\": true, \"message\": \"Servidor GSBase no devolvió datos\"}").RootElement;
            }
            return JsonSerializer.Deserialize<JsonElement>(responseJson);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error comunicando con GSBase para comando {Command}", command);
            var errorMsg = ex switch {
                SocketException => "No se pudo establecer conexión con GSBase. ¿Está el programa encendido?",
                TimeoutException => "La conexión con GSBase tardó demasiado.",
                _ => "Error interno de comunicación (Protocol error)"
            };
            return JsonDocument.Parse($"{{\"error\": true, \"message\": \"{errorMsg}\"}}").RootElement;
        }
    }
}
