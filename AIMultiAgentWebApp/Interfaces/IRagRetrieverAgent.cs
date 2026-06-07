using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Interfaces;

public interface IRagRetrieverAgent
{
    Task<IReadOnlyList<HotelServiceDocument>> RetrieveAsync(
        string query,
        int topK = 5);
}
