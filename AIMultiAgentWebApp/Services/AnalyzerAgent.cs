using AIMultiAgentWebApp.Helpers;
using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Represents an AI agent responsible for analyzing user input to identify hotel services.
    /// Implements <see cref="IAnalyzerAgent"/> for integration with the multi-agent orchestration.
    /// </summary>
    public class AnalyzerAgent : IAnalyzerAgent
    {
        private readonly ILLMService _llm;
        private readonly List<string> _hotelServices;

        /// <summary>
        /// Initializes a new instance of the <see cref="AnalyzerAgent"/> class.
        /// </summary>
        /// <param name="llm">The LLM service used to generate explanations for identified services.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="llm"/> is null.</exception>
        public AnalyzerAgent(ILLMService llm)
        {
            _llm = llm ?? throw new ArgumentNullException(nameof(llm));

            _hotelServices = new List<string>
            {
                "forrar cama",
                "entrega de comida",
                "limpeza de quarto"
            };
        }

        /// <summary>
        /// Analyzes the user input and attempts to identify the best matching hotel service.
        /// Generates a brief explanation of the identified service using the LLM.
        /// </summary>
        /// <param name="agentName">The name of the agent, used to select the appropriate prompt.</param>
        /// <param name="userInput">The input query provided by the user.</param>
        /// <param name="cancellationToken">Optional cancellation token for async operations.</param>
        /// <returns>
        /// A string containing the best matched service name and a brief explanation, separated by a comma.
        /// If no service is identified, returns "Serviço não identificado" followed by the explanation.
        /// </returns>
        public async Task<string> AnalyzeAsync(string agentName, string userInput, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return string.Empty;

            // Encontrar melhor serviço
            var bestMatch = TextVectorHelper.BestMatch(userInput, _hotelServices, out double score);

            if (score < 0.5)
            {
                bestMatch = "Serviço não identificado";
            }

            // Criar prompt para LLM
            var prompt = $"Explique brevemente o serviço '{bestMatch}' em até 200 caracteres:";

            var explanation = await _llm.GenerateTextAsync(agentName, prompt, cancellationToken);

            return $"{bestMatch},{explanation}";
        }
    }
}