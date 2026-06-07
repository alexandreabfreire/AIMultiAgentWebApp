using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services;

/// <summary>
/// In-memory implementation of a vector store for storing and retrieving
/// <see cref="HotelServiceDocument"/> instances using semantic similarity.
/// </summary>
/// <remarks>
/// This implementation is intended for development and testing purposes only.
/// It does not provide persistence, scalability, or optimized vector indexing.
/// </remarks>
public class InMemoryVectorStore : IVectorStore
{
    /// <summary>
    /// Internal storage for documents and their associated embeddings.
    /// </summary>
    private readonly List<(HotelServiceDocument Doc, float[] Vector)> _store = new();

    /// <summary>
    /// Inserts or updates a document and its embedding in the vector store.
    /// </summary>
    /// <param name="document">The hotel service document to store.</param>
    /// <param name="embedding">The vector embedding representing the semantic meaning of the document.</param>
    /// <returns>A completed task representing the asynchronous operation.</returns>
    /// <remarks>
    /// This implementation performs an append-only operation and does not replace existing entries.
    /// </remarks>
    public Task UpsertAsync(HotelServiceDocument document, float[] embedding)
    {
        _store.Add((document, embedding));
        return Task.CompletedTask;
    }

    /// <summary>
    /// Searches the vector store for documents most semantically similar to the provided query vector.
    /// </summary>
    /// <param name="queryVector">The embedding vector representing the user query.</param>
    /// <param name="topK">The maximum number of top matching documents to return.</param>
    /// <returns>
    /// A read-only list of <see cref="HotelServiceDocument"/> ordered by descending similarity score.
    /// </returns>
    /// <remarks>
    /// Similarity is calculated using cosine similarity between the query vector and stored embeddings.
    /// </remarks>
    public Task<IReadOnlyList<HotelServiceDocument>> SearchAsync(
        float[] queryVector,
        int topK)
    {
        var results = _store
            .Select(x => new
            {
                x.Doc,
                Score = Cosine(queryVector, x.Vector)
            })
            .OrderByDescending(x => x.Score)
            .Take(topK)
            .Select(x => x.Doc)
            .ToList();

        return Task.FromResult<IReadOnlyList<HotelServiceDocument>>(results);
    }

    /// <summary>
    /// Computes cosine similarity between two float vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>
    /// A similarity score between -1 and 1, where 1 indicates identical direction,
    /// 0 indicates orthogonality, and -1 indicates opposite direction.
    /// </returns>
    /// <remarks>
    /// This metric is commonly used in semantic search and embedding-based retrieval systems.
    /// </remarks>
    private static float Cosine(float[] a, float[] b)
    {
        float dot = 0, magA = 0, magB = 0;

        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            magA += a[i] * a[i];
            magB += b[i] * b[i];
        }

        return dot / (MathF.Sqrt(magA) * MathF.Sqrt(magB));
    }
}