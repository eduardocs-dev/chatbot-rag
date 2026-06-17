namespace ChatBot.Service;

public interface SimilarityService
{
    double CalculateCosineSimilarity(float[] a, float[] b);
}

public class DefaultSimilarityService : SimilarityService
{
    public double CalculateCosineSimilarity(float[] a, float[] b)
    {
        if (a.Length != b.Length)
            throw new ArgumentException("Vectors must have the same length to calculate cosine similarity.");

        double dot = 0;
        double normA = 0;
        double normB = 0;

        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        var denominator = Math.Sqrt(normA) * Math.Sqrt(normB);

        return denominator == 0 ? 0 : dot / denominator;
    }
}
