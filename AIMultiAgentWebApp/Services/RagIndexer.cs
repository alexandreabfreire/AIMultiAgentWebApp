using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services;

public class RagIndexer : IRagIndexer
{
    private readonly IEmbeddingProvider _embeddingProvider;
    private readonly IVectorStore _vectorStore;

    public RagIndexer(
        IEmbeddingProvider embeddingProvider,
        IVectorStore vectorStore)
    {
        _embeddingProvider = embeddingProvider;
        _vectorStore = vectorStore;
    }

    public async Task IndexAsync(HotelServiceDocument document)
    {
        var embedding = await _embeddingProvider.GetEmbeddingAsync(document.Content);

        await _vectorStore.UpsertAsync(document, embedding);
    }
}