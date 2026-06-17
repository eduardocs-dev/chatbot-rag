using Microsoft.Extensions.Options;
using ChatBot.Models;

namespace ChatBot.Service;

public interface ChunkingService
{
    List<string> ChunkText(string text);
}

public class DefaultChunkingService : ChunkingService
{
    private readonly RagSettings _settings;

    public DefaultChunkingService(IOptions<RagSettings> settings)
        => _settings = settings.Value;

    public List<string> ChunkText(string text)
    {
        if (_settings.Overlap >= _settings.ChunkSize)
            throw new InvalidOperationException("Overlap must be smaller than ChunkSize.");

        var paragraphs = text.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
        var chunks = new List<string>();
        var step = _settings.ChunkSize - _settings.Overlap;

        foreach (var paragraph in paragraphs)
        {
            if (paragraph.Length < _settings.ChunkSize)
            {
                chunks.Add(paragraph);
                continue;
            }

            for (var i = 0; i < paragraph.Length; i += step)
            {
                var length = Math.Min(_settings.ChunkSize, paragraph.Length - i);
                chunks.Add(paragraph.Substring(i, length));
            }
        }

        return chunks;
    }
}
