namespace AIMultiAgentWebApp.Interfaces
{
    public interface IContextualizerAgent
    {
        Task<string> ExecuteAsync(string serviceName);
    }
}
