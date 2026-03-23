namespace AIMultiAgentWebApp.Interfaces
{
    public interface IMCPService
    {
        Task<(bool exists, string serviceName, string schedule)> CheckServiceAsync(string userInput);
    }
}
