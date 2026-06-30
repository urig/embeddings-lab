using System.Net.Http.Json;

var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
Console.WriteLine(apiKey);
if (String.IsNullOrEmpty(apiKey)) { Console.WriteLine("You've forgotten to set the GEMINI_API_KEY environment variable."); return; }
var baseUrl = "https://generativelanguage.googleapis.com/v1beta/models";
var http = new HttpClient();


static float CosineSimilarity(float[] a, float[] b)
{
    // TODO: implement using the dot product and
    // the magnitude (length) of each vector.
    throw new NotImplementedException();
}


async Task<float[]> GetEmbeddingAsync(string text)
{
    var url = $"{baseUrl}/gemini-embedding-001:embedContent?key={apiKey}";
    var body = new { content = new { parts = new[] { new { text } } } };
    var res = await http.PostAsJsonAsync(url, body);
    var json = await res.Content.ReadFromJsonAsync<EmbedResponse>();
    return json!.embedding.values;
}

record EmbedResponse(Embedding embedding);
record Embedding(float[] values);