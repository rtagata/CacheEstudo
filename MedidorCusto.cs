using System.Net.Http.Json;
using System.Text.Json;

namespace CacheEstudo;

// ============================================================
// PASSO 4 - MEDIR CUSTO POR CHAMADA
// Cada chamada registra tokens de entrada e saida e vira
// dinheiro pela tabela de preco. Em producao isto alimenta
// limite por usuario, relatorio por funcionalidade e alerta
// de gasto. Precos aqui sao exemplo de modelo pago barato.
// ============================================================
public class MedidorCusto
{
    private const decimal PrecoEntradaPorMilhaoUsd = 0.15m;
    private const decimal PrecoSaidaPorMilhaoUsd = 0.60m;
    private const decimal CambioUsdBrl = 5.40m;

    private readonly HttpClient _http;
    private decimal _totalBrl;
    private int _chamadas;

    // Guarda o HttpClient usado nas chamadas.
    public MedidorCusto(HttpClient http) => _http = http;

    // Pergunta ao modelo medindo tokens e custo da chamada.
    public async Task PerguntarAsync(string rotulo, string pergunta)
    {
        var corpo = new
        {
            model = "phi3:mini",
            stream = false,
            options = new { temperature = 0.2 },
            messages = new[]
            {
                new { role = "system", content = "Responda em portugues brasileiro, direto." },
                new { role = "user", content = pergunta }
            }
        };

        var respostaHttp = await _http.PostAsJsonAsync(
            "http://localhost:11434/api/chat", corpo);
        respostaHttp.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await respostaHttp.Content.ReadAsStringAsync());
        var raiz = json.RootElement;

        var texto = raiz.GetProperty("message").GetProperty("content").GetString()!.Trim();
        var tokensEntrada = raiz.GetProperty("prompt_eval_count").GetInt32();
        var tokensSaida = raiz.GetProperty("eval_count").GetInt32();

        var custoUsd = tokensEntrada / 1_000_000m * PrecoEntradaPorMilhaoUsd
                     + tokensSaida / 1_000_000m * PrecoSaidaPorMilhaoUsd;
        var custoBrl = custoUsd * CambioUsdBrl;

        _chamadas++;
        _totalBrl += custoBrl;

        Console.WriteLine($"Chamada: {rotulo}");
        Console.WriteLine($"  Pergunta: {pergunta}");
        Console.WriteLine($"  Tokens entrada: {tokensEntrada} | Tokens saida: {tokensSaida}");
        Console.WriteLine($"  Custo desta chamada: US$ {custoUsd:F6} = R$ {custoBrl:F6}");
        Console.WriteLine($"  Resposta: {texto}");
        Console.WriteLine();
    }

    // Mostra o total acumulado e a projecao para volume de producao.
    public void MostrarTotal()
    {
        var media = _chamadas == 0 ? 0 : _totalBrl / _chamadas;
        Console.WriteLine($"Total: {_chamadas} chamadas, R$ {_totalBrl:F6}");
        Console.WriteLine($"Media por chamada: R$ {media:F6}");
        Console.WriteLine($"Projecao: 10.000 chamadas/dia = R$ {media * 10_000:F2}/dia, R$ {media * 10_000 * 30:F2}/mes");
        Console.WriteLine("E aqui que o cache dos passos anteriores paga: cada acerto e uma chamada a menos nesta conta.");
    }
}