using ChatBot.Models;

namespace ChatBot.Service;

public interface PromptBuilder
{
    Message BuildSystemPrompt(string prompt);
    Message BuildUserPrompt(string question);
    List<Message> CatchRecentMessages(int count);
}

public class DefaultPromptBuilder : PromptBuilder
{
    private readonly HistoryService _historyService;

    public DefaultPromptBuilder(HistoryService historyService)
        => _historyService = historyService;

    public Message BuildSystemPrompt(string prompt) => new()
    {
        Role = "system",
        Content = prompt
    };

    public Message BuildUserPrompt(string question) => new()
    {
        Role = "user",
        Content = question
    };

    public List<Message> CatchRecentMessages(int count)
    {
        var messages = new List<Message>
        {
            new() { Role = "system", Content = "Previous conversation for context." }
        };

        messages.AddRange(_historyService.GetRecentQuestions(count));

        messages.Add(new Message { Role = "system", Content = "Just answer the question below." });

        return messages;
    }
}
