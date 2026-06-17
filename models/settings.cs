namespace ChatBot.Models;

public class OllamaSettings
{
	public string Model { get; set; } = string.Empty;
	public string ApiUrl { get; set; } = string.Empty;
	public int TimeOutMinutes { get; set; }
	public int MaxHistorySize { get; set; }
}

public class EmbeddingSettings
{
	public string Model { get; set; } = string.Empty;
	public string ApiUrl { get; set; } = string.Empty;
}

public class RagSettings
{
	public int ChunkSize { get; set; }
	public int Overlap { get; set; }
	public int TopKResults { get; set; }
	public double SimilarityThreshold { get; set; }
}
