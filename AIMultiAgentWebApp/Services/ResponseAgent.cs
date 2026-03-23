using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Represents an AI agent responsible for generating a human-readable response
    /// based on the structured JSON data of a hotel service.
    /// Implements <see cref="IResponseAgent"/> for integration with the multi-agent orchestration system.
    /// </summary>
    public class ResponseAgent : IResponseAgent
    {
        private readonly ILLMService _llm;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseAgent"/> class.
        /// </summary>
        /// <param name="llm">The LLM service used to generate friendly text responses.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="llm"/> is null.</exception>
        public ResponseAgent(ILLMService llm)
        {
            _llm = llm ?? throw new ArgumentNullException(nameof(llm));
        }

        /// <summary>
        /// Generates a human-readable response from the JSON representation of a hotel service.
        /// </summary>
        /// <param name="agentName">
        /// The name of the agent, used by <see cref="ILLMService"/> to load the corresponding prompt (.md).
        /// </param>
        /// <param name="json">A JSON string containing <c>ServiceName</c>, <c>ServiceTime</c>, and <c>ServiceDescription</c>.</param>
        /// <param name="cancellationToken">Optional token to cancel the asynchronous operation.</param>
        /// <returns>
        /// A string containing a friendly and concise response (up to two sentences),
        /// or an empty string if the input JSON is null or whitespace.
        /// </returns>
        public async Task<string> GenerateAsync(string agentName, string json, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(json))
                return string.Empty;

            // Prompt directly in the agent's .md file (ResponseAgent.md)
            // Example content of the .md:
            // You will receive a JSON with:
            // - ServiceName
            // - ServiceTime
            // - ServiceDescription
            //
            // Use this information to generate a friendly, clear, and concise response
            // Maximum 2 sentences; indicate if the service does not exist

            var response = await _llm.GenerateTextAsync(agentName, json, cancellationToken);

            return response ?? string.Empty;
        }
    }
}