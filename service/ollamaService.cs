using Microsoft.Extensions.Options;
using ChatBot.Models;
using System.Diagnostics;

namespace ChatBot.Service;

public interface OllamaService
{
    Task<LlamaResponse?> CallLlamaAsync(List<Message> context);
}

public class DefaultOllamaService : OllamaService
{
    private readonly OllamaSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly ILogger<DefaultOllamaService> _logger;

    public DefaultOllamaService(IOptions<OllamaSettings> settings, HttpClient httpClient, ILogger<DefaultOllamaService> logger)
    {
        _settings = settings.Value;
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromMinutes(_settings.TimeOutMinutes);
        _logger = logger;
    }

    public async Task<LlamaResponse?> CallLlamaAsync(List<Message> context)
    {
        var payload = new { model = _settings.Model, messages = context, stream = false };

        var stopwatch = Stopwatch.StartNew();
        var response = await _httpClient.PostAsJsonAsync(_settings.ApiUrl, payload);
        _logger.LogInformation("Ollama call took {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Ollama call failed with status {StatusCode}", response.StatusCode);
            return null;
        }

        return await response.Content.ReadFromJsonAsync<LlamaResponse>();
    }
}
