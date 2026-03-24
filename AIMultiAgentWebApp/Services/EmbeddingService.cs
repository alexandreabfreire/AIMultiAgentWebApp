using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Provides functionality for generating and comparing embeddings to perform semantic search over hotel services.
    /// </summary>
    /// <remarks>
    /// This service is responsible for:
    /// <list type="bullet">
    /// <item><description>Initializing embeddings for all available hotel services.</description></item>
    /// <item><description>Generating embeddings for user input.</description></item>
    /// <item><description>Finding the best matching service using cosine similarity.</description></item>
    /// </list>
    /// </remarks>
    public class EmbeddingService : IEmbeddingService
    {
        private readonly IEmbeddingProvider _provider;
        private readonly List<HotelService> _services;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddingService"/> class.
        /// </summary>
        /// <param name="provider">The embedding provider used to generate vector representations.</param>
        /// <param name="services">The list of hotel services to be indexed for semantic search.</param>
        public EmbeddingService(IEmbeddingProvider provider, List<HotelService> services)
        {
            _provider = provider;
            _services = services;
        }

        /// <summary>
        /// Initializes embeddings for all hotel services that do not yet have a vector representation.
        /// </summary>
        /// <remarks>
        /// This method should be called once during application startup or initialization.
        /// It generates embeddings based on the service name and description.
        /// </remarks>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InitializeAsync()
        {
            foreach (var s in _services)
            {
                if (s.Embedding == null)
                {
                    var text = $"{s.Name} - {s.Description}";
                    s.Embedding = await _provider.GetEmbeddingAsync(text);
                }
            }
        }

        /// <summary>
        /// Finds the most semantically similar hotel service based on the provided user input.
        /// </summary>
        /// <param name="input">The user input text to be matched against available services.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><description>The best matching <see cref="HotelService"/> (or null if none is found).</description></item>
        /// <item><description>The similarity score (cosine similarity).</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method generates an embedding for the input and compares it against all precomputed service embeddings
        /// using cosine similarity to determine the closest match.
        /// </remarks>
        public async Task<(HotelService service, double score)> FindBestMatchAsync(string input)
        {
            // 1️⃣ Cria embedding do input do usuário
            var inputVec = await _provider.GetEmbeddingAsync(input);

            HotelService best = null;
            double bestScore = 0;

            // 2️⃣ Percorre todos os serviços
            foreach (var s in _services)
            {
                // Se embedding do serviço não estiver definido, pula
                if (s.Embedding == null || s.Embedding.Length == 0)
                    continue;

                // Calcula similaridade
                var sim = CosineSimilarity(inputVec, s.Embedding);

                // Atualiza melhor match
                if (sim > bestScore)
                {
                    bestScore = sim;
                    best = s;
                }
            }

            return (best, bestScore);
        }

        /// <summary>
        /// Computes the cosine similarity between two embedding vectors.
        /// </summary>
        /// <param name="a">The first embedding vector.</param>
        /// <param name="b">The second embedding vector.</param>
        /// <returns>
        /// A value between 0 and 1 representing the similarity between the two vectors.
        /// Returns 0 if either vector has zero magnitude.
        /// </returns>
        private double CosineSimilarity(float[] a, float[] b)
        {
            double dot = 0, magA = 0, magB = 0;

            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                magA += a[i] * a[i];
                magB += b[i] * b[i];
            }

            return (magA == 0 || magB == 0) ? 0 : dot / (Math.Sqrt(magA) * Math.Sqrt(magB));
        }
    }
}