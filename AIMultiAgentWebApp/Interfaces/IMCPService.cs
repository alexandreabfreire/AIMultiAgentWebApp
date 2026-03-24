namespace AIMultiAgentWebApp.Interfaces
{
    public interface IMCPService
    {
        Task<(bool exists, string name, string schedule)> CheckServiceAsync(string serviceName);
    }
}
