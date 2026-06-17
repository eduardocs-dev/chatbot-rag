using ChatBot.Repository;
using ChatBot.Models;
using Microsoft.Extensions.Options;

namespace ChatBot.Service;

public interface RagService
{
    Task<List<DocumentChunk>> GetMoreRelevantsChunks(string question);
}

public class DefaultRagService : RagService
{
    private readonly DocumentRepository _docRepository;
    private readonly SimilarityService _similarityService;
    private readonly EmbeddingService _embeddingService;
    private readonly RagSettings _settings;
    private readonly ILogger<DefaultRagService> _logger;

    public DefaultRagService(
        DocumentRepository documentRepository,
        SimilarityService similarityService,
        EmbeddingService embeddingService,
        IOptions<RagSettings> settings,
        ILogger<DefaultRagService> logger)
    {
        _docRepository = documentRepository;
        _similarityService = similarityService;
        _embeddingService = embeddingService;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<List<DocumentChunk>> GetMoreRelevantsChunks(string question)
    {
        var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

        var rankedChunks = _docRepository.GetChunks()
            .Select(chunk => new
            {
                Chunk = chunk,
                Score = _similarityService.CalculateCosineSimilarity(questionEmbedding, chunk.Embedding)
            })
            .OrderByDescending(x => x.Score)
            .ToList();

        foreach (var item in rankedChunks)
            _logger.LogDebug("Score: {Score} | Text: {Text}", item.Score, item.Chunk.Text);

        var relevantChunks = rankedChunks
            .Where(x => x.Score > _settings.SimilarityThreshold)
            .Select(x => x.Chunk)
            .Take(_settings.TopKResults)
            .ToList();

        if (relevantChunks.Count == 0 && rankedChunks.Count > 0)
            relevantChunks = [rankedChunks[0].Chunk];

        return relevantChunks;
    }
}
