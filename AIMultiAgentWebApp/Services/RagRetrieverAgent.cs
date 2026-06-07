using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services;

/// <summary>
/// Responsible for retrieving the most relevant <see cref="HotelServiceDocument"/> instances
/// based on a user query using semantic similarity search.
/// </summary>
/// <remarks>
/// This component is part of the RAG (Retrieval-Augmented Generation) pipeline.
/// It converts user queries into embeddings and performs similarity search over a vector store.
/// </remarks>
public class RagRetrieverAgent : IRagRetrieverAgent
{
    /// <summary>
    /// Service used to generate embeddings from text input.
    /// </summary>
    private readonly IEmbeddingProvider _embeddingProvider;

    /// <summary>
    /// Vector store used to perform similarity search over stored document embeddings.
    /// </summary>
    private readonly IVectorStore _vectorStore;

    /// <summary>
    /// Initializes a new instance of the <see cref="RagRetrieverAgent"/> class.
    /// </summary>
    /// <param name="embeddingProvider">
    /// Provider responsible for converting text queries into embedding vectors.
    /// </param>
    /// <param name="vectorStore">
    /// Vector storage system used to search for semantically similar documents.
    /// </param>
    public RagRetrieverAgent(
        IEmbeddingProvider embeddingProvider,
        IVectorStore vectorStore)
    {
        _embeddingProvider = embeddingProvider;
        _vectorStore = vectorStore;
    }

    /// <summary>
    /// Retrieves the most relevant hotel service documents based on a natural language query.
    /// </summary>
    /// <param name="query">
    /// The user input query in natural language.
    /// </param>
    /// <param name="topK">
    /// The maximum number of results to return. Default is 5.
    /// </param>
    /// <returns>
    /// A read-only list of <see cref="HotelServiceDocument"/> ordered by semantic similarity.
    /// </returns>
    /// <remarks>
    /// The retrieval process follows these steps:
    /// 1. Convert the user query into an embedding using <see cref="IEmbeddingProvider"/>
    /// 2. Perform a similarity search in <see cref="IVectorStore"/>
    /// 3. Return the top-K most relevant documents
    /// </remarks>
    public async Task<IReadOnlyList<HotelServiceDocument>> RetrieveAsync(
        string query,
        int topK = 5)
    {
        // 1️⃣ Generate embedding for the user query
        var queryVector = await _embeddingProvider.GetEmbeddingAsync(query);

        // 2️⃣ Perform semantic search in vector store
        return await _vectorStore.SearchAsync(queryVector, topK);
    }
}