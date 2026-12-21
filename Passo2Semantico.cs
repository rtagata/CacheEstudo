namespace CacheEstudo;

// Passo 2: pergunta com outras palavras reaproveita a resposta.
public static class Passo2Semantico
{
    // Roda pergunta original, parafrase e pergunta diferente.
    public static async Task ExecutarAsync(OllamaChat chat, OllamaEmbeddings embeddings)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 2: cache semantico ===");
        Console.WriteLine();

        var cache = new CacheSemantico(chat, embeddings);

        await cache.PerguntarAsync("qual e o horario de atendimento de segunda a sexta?");
        await cache.PerguntarAsync("que horas voces atendem durante a semana?");
        await cache.PerguntarAsync("como recupero minha senha?");
        await cache.PerguntarAsync("esqueci minha senha, como faco para recuperar?");
    }
}