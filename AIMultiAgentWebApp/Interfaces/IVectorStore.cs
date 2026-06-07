using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Interfaces;

public interface IVectorStore
{
    Task UpsertAsync(HotelServiceDocument document, float[] embedding);

    Task<IReadOnlyList<HotelServiceDocument>> SearchAsync(
        float[] queryVector,
        int topK);
}
