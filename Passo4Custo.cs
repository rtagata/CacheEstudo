namespace CacheEstudo;

// Passo 4: mede o custo de chamadas curta e longa.
public static class Passo4Custo
{
    // Roda uma pergunta curta e uma que pede resposta longa.
    public static async Task ExecutarAsync(HttpClient http)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 4: medir custo por chamada ===");
        Console.WriteLine();

        var medidor = new MedidorCusto(http);

        await medidor.PerguntarAsync("pergunta curta",
            "qual e o horario de atendimento de segunda a sexta?");
        await medidor.PerguntarAsync("resposta longa",
            "explique em detalhes, com exemplos, como funciona um fundo de investimento");

        medidor.MostrarTotal();
    }
}