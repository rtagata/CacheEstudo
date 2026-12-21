using System.Diagnostics;

namespace CacheEstudo;

// ============================================================
// PASSO 1 - CACHE DE RESPOSTA
// Pergunta ja respondida nao chama o modelo de novo: a
// resposta guardada volta na hora. Em producao isto mora
// num Redis compartilhado entre instancias; aqui, dicionario
// em memoria para ver o mecanismo funcionando.
// ============================================================
public class CacheRespostas
{
    private readonly OllamaChat _chat;
    private readonly Dictionary<string, string> _cache = new();
    private int _chamadasModelo;
    private int _acertosCache;

    // Guarda o cliente de chat que responde quando o cache nao tem.
    public CacheRespostas(OllamaChat chat) => _chat = chat;

    // Responde usando o cache quando a pergunta ja foi feita.
    public async Task PerguntarAsync(string pergunta)
    {
        var cronometro = Stopwatch.StartNew();

        if (_cache.TryGetValue(pergunta, out var guardada))
        {
            _acertosCache++;
            cronometro.Stop();
            Console.WriteLine($"Pergunta: {pergunta}");
            Console.WriteLine($"  Origem: CACHE (modelo nao foi chamado)");
            Console.WriteLine($"  Tempo: {cronometro.ElapsedMilliseconds} ms");
            Console.WriteLine($"  Resposta: {guardada}");
            Console.WriteLine();
            return;
        }

        _chamadasModelo++;
        var resposta = await _chat.PerguntarAsync(
            "Responda em portugues brasileiro, direto, em no maximo 2 linhas.",
            pergunta);
        _cache[pergunta] = resposta;
        cronometro.Stop();

        Console.WriteLine($"Pergunta: {pergunta}");
        Console.WriteLine($"  Origem: MODELO (resposta guardada no cache)");
        Console.WriteLine($"  Tempo: {cronometro.ElapsedMilliseconds} ms");
        Console.WriteLine($"  Resposta: {resposta}");
        Console.WriteLine();
    }

    // Mostra o placar: quantas chamadas o cache economizou.
    public void MostrarPlacar()
    {
        var total = _chamadasModelo + _acertosCache;
        Console.WriteLine($"Placar: {total} perguntas, {_chamadasModelo} chamadas ao modelo, {_acertosCache} servidas pelo cache.");
        Console.WriteLine($"Economia: {_acertosCache} chamada(s) que nao custaram token nem tempo de modelo.");
    }
}