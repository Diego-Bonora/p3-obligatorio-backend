using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesCasoDeUso;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace WebApi.Services;

public class GroqEvaluationService : IEquipmentEvaluationService
{
    private readonly string _apiKey;
    private static readonly HttpClient _httpClient = new();

    public GroqEvaluationService(IConfiguration configuration)
    {
        _apiKey = configuration["Groq:ApiKey"]
            ?? throw new InvalidOperationException("Groq API key no configurada.");
    }

    public (string indicator, string detail) Evaluate(Loan loan, CelestialObject celestialObject)
    {
        var equipmentJson = BuildEquipmentJson(loan, celestialObject);
        var prompt = BuildPrompt(equipmentJson);

        var requestBody = new
        {
            model = "llama-3.3-70b-versatile",
            messages = new[]
            {
                new { role = "system", content = "Eres un experto en astronomía. Evaluás si un equipo es adecuado para observar un objeto celeste. Respondés ÚNICAMENTE con un JSON con los campos 'indicador' (IDEAL, ADECUADO o NO RECOMENDABLE) y 'detalle' (string vacío si es IDEAL, sino una explicación de máximo 300 caracteres)." },
                new { role = "user", content = prompt }
            },
            response_format = new { type = "json_object" }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
        var responseJson = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                using var errDoc = JsonDocument.Parse(responseJson);
                var groqMsg = errDoc.RootElement.GetProperty("error").GetProperty("message").GetString();
                throw new Exception(groqMsg);
            }
            catch (Exception ex) when (ex.Message == responseJson || ex is JsonException || ex is KeyNotFoundException)
            {
                throw new Exception($"Error al llamar a Groq: {responseJson}");
            }
        }

        using var doc = JsonDocument.Parse(responseJson);
        var content = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "{}";

        using var resultDoc = JsonDocument.Parse(content);
        var indicator = resultDoc.RootElement.GetProperty("indicador").GetString() ?? "NO RECOMENDABLE";
        var detail = resultDoc.RootElement.GetProperty("detalle").GetString() ?? "";

        return (indicator, detail);
    }

    private string BuildEquipmentJson(Loan loan, CelestialObject celestialObject)
    {
        object equipment;

        if (loan.Camera != null)
        {
            equipment = new
            {
                telescopio = new
                {
                    apertura_mm = loan.Telescope.Opening.Value,
                    focal_mm = loan.Telescope.FocalDistance.Value,
                    relacion_focal = loan.Telescope.FocalRatio.Value
                },
                camara = new
                {
                    sensor = loan.Camera.SensorType.GetType().Name,
                    resolucion_px = loan.Camera.Resolution.Value,
                    pixel_size_um = loan.Camera.PixelSize.Value
                },
                objeto_celeste = new
                {
                    nombre = celestialObject.Name.Value,
                    tipo = celestialObject.Type.Value
                }
            };
        }
        else
        {
            equipment = new
            {
                telescopio = new
                {
                    apertura_mm = loan.Telescope.Opening.Value,
                    focal_mm = loan.Telescope.FocalDistance.Value,
                    relacion_focal = loan.Telescope.FocalRatio.Value
                },
                ocular = new
                {
                    ocular_focal_mm = loan.Eyepiece!.Diameter.Value,
                    campo_aparente_grados = loan.Eyepiece!.ViewingAngle.Value
                },
                objeto_celeste = new
                {
                    nombre = celestialObject.Name.Value,
                    tipo = celestialObject.Type.Value
                }
            };
        }

        return JsonSerializer.Serialize(equipment);
    }

    private string BuildPrompt(string equipmentJson)
    {
        return $"Evaluá si el siguiente equipo astronómico es adecuado para observar el objeto celeste indicado: {equipmentJson}";
    }
}
