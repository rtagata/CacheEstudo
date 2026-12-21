namespace CacheEstudo;

// Passo 1: mesma pergunta duas vezes, a segunda sai do cache.
public static class Passo1Cache
{
    // Roda as perguntas de prova e mostra o placar do cache.
    public static async Task ExecutarAsync(OllamaChat chat)
    {
        Console.WriteLine("=== Passo 1: cache de resposta ===");
        Console.WriteLine();

        var cache = new CacheRespostas(chat);

        await cache.PerguntarAsync("qual e o horario de atendimento de segunda a sexta?");
        await cache.PerguntarAsync("qual e o horario de atendimento de segunda a sexta?");
        await cache.PerguntarAsync("como recupero minha senha?");
        await cache.PerguntarAsync("qual e o horario de atendimento de segunda a sexta?");

        cache.MostrarPlacar();
    }
}