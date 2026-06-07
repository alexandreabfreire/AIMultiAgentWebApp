using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services;

public class RagRetrieverAgent : IRagRetrieverAgent
{
    private readonly IEmbeddingProvider _embeddingProvider;
    private readonly IVectorStore _vectorStore;

    public RagRetrieverAgent(
        IEmbeddingProvider embeddingProvider,
        IVectorStore vectorStore)
    {
        _embeddingProvider = embeddingProvider;
        _vectorStore = vectorStore;
    }

    public async Task<IReadOnlyList<HotelServiceDocument>> RetrieveAsync(
        string query,
        int topK = 5)
    {
        // 1️⃣ gera embedding da pergunta do usuário
        var queryVector = await _embeddingProvider.GetEmbeddingAsync(query);

        // 2️⃣ busca no vector store
        return await _vectorStore.SearchAsync(queryVector, topK);
    }
}