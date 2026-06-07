using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services;

public class InMemoryVectorStore : IVectorStore
{
    private readonly List<(HotelServiceDocument Doc, float[] Vector)> _store = new();

    public Task UpsertAsync(HotelServiceDocument document, float[] embedding)
    {
        _store.Add((document, embedding));
        return Task.CompletedTask;
    }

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
