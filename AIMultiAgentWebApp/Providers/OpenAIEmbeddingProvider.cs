using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Providers
{
    /// <summary>
    /// Provides embeddings for input text using the OpenAI Embeddings API.
    /// </summary>
    /// <remarks>
    /// This provider sends a POST request to the OpenAI API endpoint and retrieves the embedding vector
    /// for the specified input text. It uses the "text-embedding-3-small" model by default.
    /// </remarks>
    public class OpenAIEmbeddingProvider : IEmbeddingProvider
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIEmbeddingProvider"/> class.
        /// </summary>
        /// <param name="http">HttpClient used to communicate with the OpenAI API.</param>
        /// <param name="config">Configuration object to retrieve the OpenAI API key.</param>
        private readonly string _model;

        public OpenAIEmbeddingProvider(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["OpenAI:ApiKey"];
            _model = config["OpenAI:EmbeddingModel"] ?? "text-embedding-3-small";
        }

        /// <summary>
        /// Generates an embedding vector for the specified input text.
        /// </summary>
        /// <param name="text">The input text to embed.</param>
        /// <returns>A float array representing the embedding vector of the input text.</returns>
        /// <exception cref="HttpRequestException">Thrown if the HTTP request fails or the status code is not successful.</exception>
        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            var request = new
            {
                model = _model,
                input = text
            };

            using var message = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/embeddings")
            {
                Content = JsonContent.Create(request)
            };
            message.Headers.Add("Authorization", $"Bearer {_apiKey}");

            var response = await _http.SendAsync(message);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OpenAIEmbeddingResponse>();
            return result.data[0].embedding;
        }

        /// <summary>
        /// Represents the response returned by the OpenAI Embeddings API.
        /// </summary>
        private class OpenAIEmbeddingResponse
        {
            public OpenAIEmbeddingData[] data { get; set; }
        }

        /// <summary>
        /// Represents a single embedding entry in the OpenAI response.
        /// </summary>
        private class OpenAIEmbeddingData
        {
            public float[] embedding { get; set; }
        }
    }
}