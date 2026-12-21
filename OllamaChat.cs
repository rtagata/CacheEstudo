using System.Net.Http.Json;
using System.Text.Json;

namespace CacheEstudo;

// Cliente minimo do Ollama local para chat.
public class OllamaChat
{
    private readonly HttpClient _http;

    // Guarda o HttpClient usado nas chamadas.
    public OllamaChat(HttpClient http) => _http = http;

    // Pergunta ao modelo local e devolve o texto da resposta.
    public async Task<string> PerguntarAsync(string sistema, string pergunta)
    {
        var corpo = new
        {
            model = "phi3:mini",
            stream = false,
            options = new { temperature = 0.2 },
            messages = new[]
            {
                new { role = "system", content = sistema },
                new { role = "user", content = pergunta }
            }
        };

        var resposta = await _http.PostAsJsonAsync(
            "http://localhost:11434/api/chat", corpo);
        resposta.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await resposta.Content.ReadAsStringAsync());
        return json.RootElement
            .GetProperty("message")
            .GetProperty("content")
            .GetString()!
            .Trim();
    }
}