namespace AIMultiAgentWebApp.Interfaces
{
    public interface IResponseGeneratorAgent
    {
        Task<string> ExecuteAsync(string serviceJson);
    }
}
