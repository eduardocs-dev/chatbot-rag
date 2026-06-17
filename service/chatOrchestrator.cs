using ChatBot.Models;
using ChatBot.Repository;

namespace ChatBot.Service;

public interface ChatOrchestrator
{
    Task<List<Message>> BuildContextWithDoc(string question, bool useDocumentSearch);
}

public class DefaultChatOrchestrator : ChatOrchestrator
{
    private readonly RagService _ragService;
    private readonly HistoryService _historyService;
    private readonly HistoryRepository _historyRepository;
    private readonly PromptBuilder _promptBuilder;

    public DefaultChatOrchestrator(
        RagService ragService,
        HistoryService historyService,
        HistoryRepository historyRepository,
        PromptBuilder promptBuilder)
    {
        _ragService = ragService;
        _historyService = historyService;
        _historyRepository = historyRepository;
        _promptBuilder = promptBuilder;
    }

    public async Task<List<Message>> BuildContextWithDoc(string question, bool useDocumentSearch)
    {
        await _historyRepository.Load();

        var context = new List<Message>();

        if (useDocumentSearch)
        {
            var relevantChunks = await _ragService.GetMoreRelevantsChunks(question);
            var chunksText = string.Join("\n\n", relevantChunks.Select(c => c.Text));

            var systemPrompt = _promptBuilder.BuildSystemPrompt(
                "You are a document assistant. Answer using only the informations below.");

            var documentContext = _promptBuilder.BuildSystemPrompt($"Relevant document: {chunksText}");

            context.Add(systemPrompt);
            context.Add(documentContext);
        }

        var recentQuestions = _promptBuilder.CatchRecentMessages(4);
        var userMessage = _promptBuilder.BuildUserPrompt(question);

        _historyService.AddMessageToHistory(userMessage);
        await _historyRepository.Save();

        context.AddRange(recentQuestions);
        context.Add(userMessage);

        return context;
    }
}
