using AIMultiAgentWebApp.Models;

public interface IResponseGeneratorAgent
{
    Task<string> ExecuteAsync(
        string userInput,
        IReadOnlyList<HotelServiceDocument> context,
        IReadOnlyList<(string Role, string Content)> history);
}