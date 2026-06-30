using System.Net.Http.Json;

var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
if (String.IsNullOrEmpty(apiKey)) { Console.WriteLine("You've forgotten to set the GEMINI_API_KEY environment variable."); return; }
var baseUrl = "https://generativelanguage.googleapis.com/v1beta/models";
var http = new HttpClient();


var pairs = new[] { ("dog", "puppy"), ("dog", "dog") };
foreach (var (x, y) in pairs)
{
    var vx = await GetEmbeddingAsync(x);
    var vy = await GetEmbeddingAsync(y);
    Console.WriteLine($"{x} vs {y}: {CosineSimilarity(vx, vy):F3}");
}


static float CosineSimilarity(float[] a, float[] b)
{
    if (a == null) throw new ArgumentNullException(nameof(a));
    if (b == null) throw new ArgumentNullException(nameof(b));
    if (a.Length != b.Length) throw new ArgumentException("Vectors must have the same length.", nameof(b));

    double dot = 0.0;
    double normA = 0.0;
    double normB = 0.0;

    for (int i = 0; i < a.Length; i++)
    {
        double ai = a[i];
        double bi = b[i];
        dot += ai * bi;
        normA += ai * ai;
        normB += bi * bi;
    }

    if (normA == 0.0 || normB == 0.0)
        return 0f;

    return (float)(dot / (Math.Sqrt(normA) * Math.Sqrt(normB)));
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