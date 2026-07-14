using System.Text;
using System.Text.Json;

namespace DocMind.Api.Services;

public class EmbeddingService
{
    private readonly HttpClient _http;

    public EmbeddingService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:11434")
        };
    
    }

    public async Task<float[]> GetEmbeddingAsync (string text)
    {   
    var payload = new { model = "nomic-embed-text", prompt = text };
    var json = JsonSerializer.Serialize(payload);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var response = await _http.PostAsync("/api/embeddings", content);
    var body = await response.Content.ReadAsStringAsync();

    var result = JsonSerializer.Deserialize<JsonElement>(body);
    var embedding = result.GetProperty("embedding")
    .EnumerateArray()
    .Select(x => x.GetSingle())
    .ToArray();

    return embedding;
    }   
}    