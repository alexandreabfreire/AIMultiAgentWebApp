using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Interfaces
{
    public interface IMemoryService
    {
        void AddMessage(string role, string content);

        IReadOnlyList<(string Role, string Content)> GetHistory();
    }
}
