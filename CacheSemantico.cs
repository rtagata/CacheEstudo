using System.Diagnostics;

namespace CacheEstudo;

// ============================================================
// PASSO 2 - CACHE SEMANTICO
// Pergunta parecida com outra ja respondida reaproveita a
// resposta, comparando embeddings por similaridade. O
// limiar decide: baixo demais entrega resposta errada,
// alto demais nunca acerta. Em producao a busca e no banco
// vetorial; aqui, lista em memoria para ver o mecanismo.
// ============================================================
public class CacheSemantico
{
    private const double Limiar = 0.80;

    private readonly OllamaChat _chat;
    private readonly OllamaEmbeddings _embeddings;
    private readonly List<(string Pergunta, float[] Vetor, string Resposta)> _itens = new();

    // Guarda os clientes de chat e embeddings.
    public CacheSemantico(OllamaChat chat, OllamaEmbeddings embeddings)
    {
        _chat = chat;
        _embeddings = embeddings;
    }

    // Responde reaproveitando resposta parecida quando passa do limiar.
    public async Task PerguntarAsync(string pergunta)
    {
        var cronometro = Stopwatch.StartNew();
        var vetor = await _embeddings.GerarAsync($"search_query: {pergunta}");

        (string Pergunta, float[] Vetor, string Resposta)? melhor = null;
        var melhorSimilaridade = -1.0;
        foreach (var item in _itens)
        {
            var similaridade = Similaridade.Cosseno(vetor, item.Vetor);
            if (similaridade > melhorSimilaridade)
            {
                melhorSimilaridade = similaridade;
                melhor = item;
            }
        }

        Console.WriteLine($"Pergunta: {pergunta}");

        if (melhor != null && melhorSimilaridade >= Limiar)
        {
            cronometro.Stop();
            Console.WriteLine($"  Parecida com: {melhor.Value.Pergunta}");
            Console.WriteLine($"  Similaridade: {melhorSimilaridade:F4} (limiar {Limiar})");
            Console.WriteLine($"  Decisao: CACHE SEMANTICO, modelo nao chamado");
            Console.WriteLine($"  Tempo: {cronometro.ElapsedMilliseconds} ms");
            Console.WriteLine($"  Resposta: {melhor.Value.Resposta}");
            Console.WriteLine();
            return;
        }

        var resposta = await _chat.PerguntarAsync(
            "Responda em portugues brasileiro, direto, em no maximo 2 linhas.",
            pergunta);
        _itens.Add((pergunta, vetor, resposta));
        cronometro.Stop();

        Console.WriteLine(melhor == null
            ? "  Parecida com: nada no cache ainda"
            : $"  Mais parecida: {melhor.Value.Pergunta} (similaridade {melhorSimilaridade:F4}, abaixo do limiar {Limiar})");
        Console.WriteLine($"  Decisao: MODELO, resposta guardada no cache");
        Console.WriteLine($"  Tempo: {cronometro.ElapsedMilliseconds} ms");
        Console.WriteLine($"  Resposta: {resposta}");
        Console.WriteLine();
    }
}