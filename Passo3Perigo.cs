namespace CacheEstudo;

// ============================================================
// PASSO 3 - QUANDO CACHE E PERIGOSO
// Resposta pessoal em cache compartilhado vaza para outro
// usuario. Defesa: chave inclui quem pergunta quando a
// resposta e pessoal, e todo item tem TTL, prazo de
// validade, depois do qual o modelo e chamado de novo.
// ============================================================
public static class Passo3Perigo
{
    // Simula a consulta de saldo que viria do sistema real.
    private static string ConsultarSaldo(string usuario) =>
        usuario == "rafael" ? "Seu saldo e R$ 12.340,00." : "Seu saldo e R$ 890,00.";

    // Mostra o vazamento e depois a versao corrigida.
    public static async Task ExecutarAsync()
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 3: quando cache e perigoso ===");
        Console.WriteLine();

        Console.WriteLine("--- Jeito errado: chave so com a pergunta ---");
        var cacheErrado = new Dictionary<string, string>();

        var pergunta = "qual e o meu saldo?";
        cacheErrado[pergunta] = ConsultarSaldo("rafael");
        Console.WriteLine($"Rafael pergunta: {pergunta}");
        Console.WriteLine($"  Resposta: {cacheErrado[pergunta]}");

        Console.WriteLine($"Outro usuario pergunta: {pergunta}");
        Console.WriteLine($"  Resposta servida pelo cache: {cacheErrado[pergunta]}");
        Console.WriteLine("  PROBLEMA: o outro usuario viu o saldo do Rafael.");
        Console.WriteLine();

        Console.WriteLine("--- Jeito certo: chave com usuario e TTL ---");
        var cacheCerto = new Dictionary<string, (string Resposta, DateTime Expira)>();
        var ttl = TimeSpan.FromSeconds(2);

        // Responde com cache por usuario, respeitando o prazo de validade.
        string Responder(string usuario)
        {
            var chave = $"{usuario}:{pergunta}";
            if (cacheCerto.TryGetValue(chave, out var item)
                && DateTime.Now < item.Expira)
            {
                Console.WriteLine($"{usuario} pergunta: {pergunta}");
                Console.WriteLine($"  Origem: CACHE do proprio usuario, dentro do TTL");
                Console.WriteLine($"  Resposta: {item.Resposta}");
                return item.Resposta;
            }

            var resposta = ConsultarSaldo(usuario);
            cacheCerto[chave] = (resposta, DateTime.Now + ttl);
            Console.WriteLine($"{usuario} pergunta: {pergunta}");
            Console.WriteLine($"  Origem: SISTEMA, resposta guardada so para {usuario} por {ttl.TotalSeconds} s");
            Console.WriteLine($"  Resposta: {resposta}");
            return resposta;
        }

        Responder("rafael");
        Responder("outro");
        Responder("rafael");

        Console.WriteLine();
        Console.WriteLine("Esperando o TTL de 2 segundos vencer...");
        await Task.Delay(2500);
        Responder("rafael");
        Console.WriteLine("  O item expirou, o sistema foi consultado de novo: dado velho nao e servido.");
    }
}