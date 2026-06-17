using System.Text.Json;

namespace ChatBot.Repository;

public interface DocumentRepository
{
    void SetChunk(DocumentChunk chunk);
    List<DocumentChunk> GetChunks();
    bool HasDocument();
    Task Save();
    Task Load();
    void Clear();
}

public class DefaultDocumentRepository : DocumentRepository
{
    private const string StorageFilePath = "documents.json";

    public List<DocumentChunk> Chunks { get; private set; } = [];

    public void SetChunk(DocumentChunk chunk) => Chunks.Add(chunk);

    public List<DocumentChunk> GetChunks() => Chunks;

    public bool HasDocument() => Chunks.Any();

    public async Task Save()
    {
        var json = JsonSerializer.Serialize(Chunks, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(StorageFilePath, json);
    }

    public async Task Load()
    {
        if (!File.Exists(StorageFilePath))
            return;

        var json = await File.ReadAllTextAsync(StorageFilePath);
        Chunks = JsonSerializer.Deserialize<List<DocumentChunk>>(json) ?? [];
    }

    public void Clear()
    {
        if (File.Exists(StorageFilePath))
            File.Delete(StorageFilePath);

        Chunks.Clear();
    }
}
