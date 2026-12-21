using CacheEstudo;

var http = new HttpClient();
await Passo1Cache.ExecutarAsync(new OllamaChat(http));

await Passo2Semantico.ExecutarAsync(
    new OllamaChat(http), new OllamaEmbeddings(http));
    
    
await Passo3Perigo.ExecutarAsync();

await Passo4Custo.ExecutarAsync(http);

await Passo5Reduzir.ExecutarAsync(http);