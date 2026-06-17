using Microsoft.AspNetCore.Mvc;
using ChatBot.Models;
using ChatBot.Service;
using ChatBot.Repository;

namespace ChatBot.EndPoint;

[ApiController]
[Route("api/[Controller]")]
public class ChatController : ControllerBase
{
    private readonly HistoryService _historyService;
    private readonly ChatOrchestrator _chatOrchestrator;
    private readonly FileService _fileService;
    private readonly OllamaService _ollamaService;
    private readonly DocumentRepository _docRepository;
    private readonly IndexingService _indexingService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(
        HistoryService historyService,
        FileService fileService,
        OllamaService ollamaService,
        ChatOrchestrator chatOrchestrator,
        DocumentRepository documentRepository,
        IndexingService indexingService,
        ILogger<ChatController> logger)
    {
        _historyService = historyService;
        _fileService = fileService;
        _ollamaService = ollamaService;
        _chatOrchestrator = chatOrchestrator;
        _docRepository = documentRepository;
        _indexingService = indexingService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> SendAMessage([FromBody] ChatRequest request)
    {
        try
        {
            await _docRepository.Load();

            var context = await _chatOrchestrator.BuildContextWithDoc(request.Message, request.UseDocumentSearch);

            _logger.LogDebug("Context built with {Count} messages", context.Count);
            foreach (var message in context)
                _logger.LogDebug("{Role} | {Content}", message.Role, message.Content);

            var llamaResponse = await _ollamaService.CallLlamaAsync(context);

            if (llamaResponse == null)
                return BadRequest(new { message = "An error occurred while calling Ollama." });

            return Ok(new { Response = llamaResponse.Message.Content });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process chat message");
            return StatusCode(500, new { error = "An unexpected error occurred while processing the message." });
        }
    }

    [HttpPost("clear")]
    public IActionResult ClearContext()
    {
        _historyService.ClearHistoryMessages();
        _docRepository.Clear();

        return Ok(new { message = "Context was cleared." });
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var text = await _fileService.ExtractText(file);

        await _indexingService.IndexDocumentAsync(text);
        await _docRepository.Save();

        return Ok(new { Length = text.Length });
    }
}
