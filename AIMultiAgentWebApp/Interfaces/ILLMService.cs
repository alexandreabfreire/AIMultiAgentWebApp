namespace AIMultiAgentWebApp.Interfaces
{
    public interface ILLMService
    {
        Task<string> GenerateTextAsync(string agentName, string input, CancellationToken cancellationToken = default);
    }
}
