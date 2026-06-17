using ChatBot.Repository;

namespace ChatBot.Service;

public interface IndexingService
{
    Task IndexDocumentAsync(string documentText);
}

public class DefaultIndexingService : IndexingService
{
    private readonly ChunkingService _chunkingService;
    private readonly EmbeddingService _embeddingService;
    private readonly DocumentRepository _docRepository;
    private readonly ILogger<DefaultIndexingService> _logger;

    public DefaultIndexingService(
        ChunkingService chunkingService,
        EmbeddingService embeddingService,
        DocumentRepository documentRepository,
        ILogger<DefaultIndexingService> logger)
    {
        _chunkingService = chunkingService;
        _embeddingService = embeddingService;
        _docRepository = documentRepository;
        _logger = logger;
    }

    public async Task IndexDocumentAsync(string documentText)
    {
        var chunks = _chunkingService.ChunkText(documentText);

        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk);

            _docRepository.SetChunk(new DocumentChunk
            {
                Text = chunk,
                Embedding = embedding
            });
        }

        _logger.LogInformation("Indexed {ChunkCount} chunks", chunks.Count);
    }
}
