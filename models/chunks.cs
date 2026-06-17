public class DocumentChunk
{
	public string Text { get; set; } = string.Empty;
	public float[] Embedding { get; set; } = [];
}

public class EmbeddingResponse
{
	public float[] Embedding { get; set;} = [];
}

public class Documents
{
	public List<DocumentChunk> Chunks { get; set; } = [];
}

