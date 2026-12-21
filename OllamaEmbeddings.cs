using System.Net.Http.Json;
using System.Text.Json;

namespace CacheEstudo;

// Cliente minimo do Ollama local para embeddings.
public class OllamaEmbeddings
{
    private readonly HttpClient _http;

    // Guarda o HttpClient usado nas chamadas.
    public OllamaEmbeddings(HttpClient http) => _http = http;

    // Transforma texto em vetor usando o modelo multilíngue local.
    public async Task<float[]> GerarAsync(string texto)
    {
        var corpo = new { model = "bge-m3", prompt = texto };
        var resposta = await _http.PostAsJsonAsync(
            "http://localhost:11434/api/embeddings", corpo);
        resposta.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await resposta.Content.ReadAsStringAsync());
        return json.RootElement
            .GetProperty("embedding")
            .EnumerateArray()
            .Select(e => e.GetSingle())
            .ToArray();
    }
}