using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Interfaces
{
    public interface IMemoryService
    {
        void AddMessage(string role, string content);
        List<ChatMessage> GetHistory();
    }
}
