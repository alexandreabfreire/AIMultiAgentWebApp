using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Providers
{
    /// <summary>
    /// Provides embeddings for input text using the Ollama embedding API.
    /// </summary>
    /// <remarks>
    /// This provider sends the text as an array to the Ollama local endpoint
    /// and retrieves the embedding vector corresponding to the first element.
    /// It supports specifying a model, such as "phi3" or "embeddinggemma".
    /// </remarks>
    public class OllamaEmbeddingProvider : IEmbeddingProvider
    {
        private readonly HttpClient _http;
        private readonly string _model;

        /// <summary>
        /// Initializes a new instance of the <see cref="OllamaEmbeddingProvider"/> class.
        /// </summary>
        /// <param name="http">HttpClient used to communicate with the Ollama server.</param>
        /// <param name="model">The embedding model to use (default is "phi3").</param>
        public OllamaEmbeddingProvider(HttpClient http, string model = "phi3")
        {
            _http = http;
            _model = model;
        }

        /// <summary>
        /// Generates an embedding vector for the specified input text.
        /// </summary>
        /// <param name="text">The input text to embed.</param>
        /// <returns>A float array representing the embedding vector of the input text.</returns>
        /// <exception cref="HttpRequestException">Thrown if the HTTP request fails or the status code is not successful.</exception>
        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            // Sends the input as an array of strings
            var response = await _http.PostAsJsonAsync(
                "http://localhost:11434/api/embed",
                new
                {
                    model = _model,
                    input = new string[] { text }
                }
            );

            // Throws an exception if the response status is not successful
            response.EnsureSuccessStatusCode();

            // Reads and deserializes the response
            var result = await response.Content.ReadFromJsonAsync<OllamaResponse>();

            // Returns the embedding of the first element
            return result.embeddings[0];
        }

        /// <summary>
        /// Represents the response structure returned by the Ollama embedding API.
        /// </summary>
        private class OllamaResponse
        {
            /// <summary>
            /// Each input returns a vector; outer array corresponds to input array elements.
            /// </summary>
            public float[][] embeddings { get; set; }
        }
    }
}