using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Interfaces;

public interface IRagIndexer
{
    Task IndexAsync(HotelServiceDocument document);
}
