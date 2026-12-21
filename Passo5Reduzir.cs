using System.Net.Http.Json;
using System.Text.Json;

namespace CacheEstudo;

// ============================================================
// PASSO 5 - REDUZIR CUSTO
// Saida e o token caro: limitar tamanho da resposta e a
// alavanca mais barata. Comparacao lado a lado da mesma
// pergunta sem limite e com system curto mais teto de
// tokens, para julgar economia contra qualidade.
// ============================================================
public static class Passo5Reduzir
{
    // Roda a mesma pergunta sem limite e com limite de saida.
    public static async Task ExecutarAsync(HttpClient http)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 5: reduzir custo ===");
        Console.WriteLine();

        var pergunta = "explique como funciona um fundo de investimento";

        var semLimite = await ChamarAsync(http, pergunta,
            "Responda em portugues brasileiro.", null);
        var comLimite = await ChamarAsync(http, pergunta,
            "Responda em portugues brasileiro, direto, em no maximo 3 linhas.", 80);

        Console.WriteLine("--- Sem limite ---");
        Console.WriteLine($"  Tokens saida: {semLimite.TokensSaida}");
        Console.WriteLine($"  Resposta: {semLimite.Texto}");
        Console.WriteLine();
        Console.WriteLine("--- Com limite (system curto + teto de 80 tokens) ---");
        Console.WriteLine($"  Tokens saida: {comLimite.TokensSaida}");
        Console.WriteLine($"  Resposta: {comLimite.Texto}");
        Console.WriteLine();

        var economia = 100.0 * (semLimite.TokensSaida - comLimite.TokensSaida)
                       / semLimite.TokensSaida;
        Console.WriteLine($"Economia de tokens de saida: {economia:F0}%");
        Console.WriteLine("Julga a qualidade: a resposta curta ainda responde a pergunta?");
        Console.WriteLine("Somando cache na frente e modelo menor para tarefa simples, e assim que a conta cai em producao.");
    }

    // Chama o modelo com system e teto de tokens opcionais.
    private static async Task<(string Texto, int TokensSaida)> ChamarAsync(
        HttpClient http, string pergunta, string sistema, int? tetoTokens)
    {
        var opcoes = new Dictionary<string, object>
        {
            ["temperature"] = 0.2
        };
        if (tetoTokens.HasValue)
            opcoes["num_predict"] = tetoTokens.Value;

        var corpo = new
        {
            model = "phi3:mini",
            stream = false,
            options = opcoes,
            messages = new[]
            {
                new { role = "system", content = sistema },
                new { role = "user", content = pergunta }
            }
        };

        var respostaHttp = await http.PostAsJsonAsync(
            "http://localhost:11434/api/chat", corpo);
        respostaHttp.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await respostaHttp.Content.ReadAsStringAsync());
        var raiz = json.RootElement;

        return (
            raiz.GetProperty("message").GetProperty("content").GetString()!.Trim(),
            raiz.GetProperty("eval_count").GetInt32());
    }
}