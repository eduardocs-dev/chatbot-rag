using System.Text.Json.Serialization;

namespace ChatBot.Models;

public class ChatRequest
{
	public string Message { get; set; } = string.Empty;
	public bool UseDocumentSearch { get; set; } = false;
}

public class Message
{
	[JsonPropertyName("role")]
	public string Role { get; set; } = string.Empty;
	[JsonPropertyName("content")]
	public string Content { get; set; } = string.Empty;
}

public class LlamaResponse
{
	[JsonPropertyName("message")]
	public Message Message { get; set; } = new();
}

public enum Role { User, Assistant };
