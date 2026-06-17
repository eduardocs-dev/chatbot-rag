using Microsoft.Extensions.Options;
using ChatBot.Models;

namespace ChatBot.Service;

public interface EmbeddingService
{
    Task<float[]> GenerateEmbeddingAsync(string text);
}

public class DefaultEmbeddingService : EmbeddingService
{
    private readonly EmbeddingSettings _settings;
    private readonly HttpClient _httpClient;

    public DefaultEmbeddingService(IOptions<EmbeddingSettings> settings, HttpClient httpClient)
    {
        _settings = settings.Value;
        _httpClient = httpClient;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var body = new { model = _settings.Model, prompt = text };
        var response = await _httpClient.PostAsJsonAsync(_settings.ApiUrl, body);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();

        if (result is null)
            throw new InvalidOperationException("Embedding service returned an empty response.");

        return result.Embedding;
    }
}
