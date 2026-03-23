using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Represents an AI agent responsible for normalizing and structuring user input.
    /// Implements <see cref="INormalizerAgent"/> for integration with the multi-agent orchestration system.
    /// </summary>
    public class NormalizerAgent : INormalizerAgent
    {
        private readonly ILLMService _llm;

        /// <summary>
        /// Initializes a new instance of the <see cref="NormalizerAgent"/> class.
        /// </summary>
        /// <param name="llm">The LLM service used to normalize input text.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="llm"/> is null.</exception>
        public NormalizerAgent(ILLMService llm)
        {
            _llm = llm ?? throw new ArgumentNullException(nameof(llm));
        }

        /// <summary>
        /// Normalizes user input using the specified agent.
        /// </summary>
        /// <param name="agentName">The name of the agent, which corresponds to the prompt file (.md).</param>
        /// <param name="input">The text input to be normalized.</param>
        /// <returns>
        /// A string representing the normalized output from the LLM.
        /// Returns an empty string if the LLM output is null.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="agentName"/> or <paramref name="input"/> is null, empty, or whitespace.
        /// </exception>
        public async Task<string> NormalizeAsync(string agentName, string input)
        {
            if (string.IsNullOrWhiteSpace(agentName))
                throw new ArgumentException("Agent name cannot be empty.", nameof(agentName));

            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Input cannot be empty.", nameof(input));

            // Call LLMService with the agent name and input
            var result = await _llm.GenerateTextAsync(agentName, input);

            return result ?? string.Empty;
        }
    }
}