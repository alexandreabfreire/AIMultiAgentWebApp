namespace AIMultiAgentWebApp.Interfaces
{
    public interface IAnalyzerAgent
    {
        Task<string> AnalyzeAsync(
            string agentName,
            string userInput,
            CancellationToken cancellationToken = default);
    }
}
