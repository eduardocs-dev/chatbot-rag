using System.Text.Json;
using ChatBot.Models;

namespace ChatBot.Repository;

public interface HistoryRepository
{
    List<Message> Messages { get; }
    void AddMessage(Message message);
    Task Save();
    Task Load();
    void Clear();
}

public class DefaultHistoryRepository : HistoryRepository
{
    private const string StorageFilePath = "history.json";

    public List<Message> Messages { get; private set; } = [];

    public void AddMessage(Message message) => Messages.Add(message);

    public async Task Save()
    {
        var json = JsonSerializer.Serialize(Messages, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(StorageFilePath, json);
    }

    public async Task Load()
    {
        if (!File.Exists(StorageFilePath))
            return;

        var json = await File.ReadAllTextAsync(StorageFilePath);
        Messages = JsonSerializer.Deserialize<List<Message>>(json) ?? [];
    }

    public void Clear()
    {
        if (File.Exists(StorageFilePath))
            File.Delete(StorageFilePath);

        Messages.Clear();
    }
}
