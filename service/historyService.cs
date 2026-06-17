using ChatBot.Models;
using ChatBot.Repository;

namespace ChatBot.Service;

public interface HistoryService
{
    void ClearHistoryMessages();
    void AddMessageToHistory(Message message);
    List<Message> GetRecentQuestions(int numberOfRecentMessages);
}

public class DefaultHistoryService : HistoryService
{
    private readonly HistoryRepository _historyRepository;

    public DefaultHistoryService(HistoryRepository historyRepository)
        => _historyRepository = historyRepository;

    public void ClearHistoryMessages() => _historyRepository.Clear();

    public void AddMessageToHistory(Message message)
    {
        if (message.Role != "user" && message.Role != "assistant")
            throw new ArgumentOutOfRangeException(nameof(message.Role));

        _historyRepository.AddMessage(message);
    }

    public List<Message> GetRecentQuestions(int numberOfRecentMessages) => _historyRepository.Messages
        .Where(x => x.Role == "user")
        .TakeLast(numberOfRecentMessages)
        .ToList();
}
