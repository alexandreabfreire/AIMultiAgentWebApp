using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Interfaces
{
    public interface IEmbeddingService
    {
        Task InitializeAsync();

        Task<(HotelService service, double score)> FindBestMatchAsync(string input);
    }
}
