namespace AIMultiAgentWebApp.Interfaces
{
    public interface IResponseAgent
    {
        Task<string> GenerateAsync(
            string agentName,
            string json,
            CancellationToken cancellationToken = default);
    }
}
