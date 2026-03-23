namespace AIMultiAgentWebApp.Interfaces
{
    public interface INormalizerAgent
    {
        Task<string> NormalizeAsync(string agentName, string input);
    }
}
