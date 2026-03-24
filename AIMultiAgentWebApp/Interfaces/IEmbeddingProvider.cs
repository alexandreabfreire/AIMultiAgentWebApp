namespace AIMultiAgentWebApp.Interfaces
{
    public interface IEmbeddingProvider
    {
        Task<float[]> GetEmbeddingAsync(string text);
    }
}
