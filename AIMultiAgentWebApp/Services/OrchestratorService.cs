using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;
using System.Text.Json;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Coordinates the execution of multiple AI agents to process user input, 
    /// normalize the data, validate the existence of hotel services, and generate a human-readable response.
    /// </summary>
    public class OrchestratorService
    {
        private readonly IAnalyzerAgent _analyzer;
        private readonly INormalizerAgent _normalizer;
        private readonly IMCPService _mcp;
        private readonly IResponseAgent _responseAgent;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrchestratorService"/> class.
        /// </summary>
        /// <param name="analyzer">The analyzer agent responsible for interpreting user input.</param>
        /// <param name="normalizer">The normalizer agent responsible for structuring and cleaning data.</param>
        /// <param name="mcp">The Model Context Protocol service for verifying service existence.</param>
        /// <param name="responseAgent">The response agent responsible for generating a human-readable response.</param>
        public OrchestratorService(
            IAnalyzerAgent analyzer,
            INormalizerAgent normalizer,
            IMCPService mcp,
            IResponseAgent responseAgent)
        {
            _analyzer = analyzer;
            _normalizer = normalizer;
            _mcp = mcp;
            _responseAgent = responseAgent;
        }

        /// <summary>
        /// Executes the orchestration pipeline for the given user input.
        /// </summary>
        /// <param name="userInput">The input query provided by the user.</param>
        /// <returns>
        /// A human-readable response string indicating the requested service information, 
        /// including service name, availability, and description.
        /// </returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="userInput"/> is null, empty, or whitespace.</exception>
        public async Task<string> ExecuteAsync(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                throw new ArgumentException("User input cannot be empty.");

            // 1️⃣ Explicação
            var explanation = await _analyzer.AnalyzeAsync("AnalyzerAgent", userInput);
            if (string.IsNullOrWhiteSpace(explanation))
                explanation = "Serviço não encontrado.";

            // 2️⃣ MCP
            var (exists, serviceName, schedule) = await _mcp.CheckServiceAsync(userInput);

            // 3️⃣ Normalizer → JSON
            var inputForNormalizer = $"{(exists ? serviceName : userInput)},{(exists ? schedule : "não existe")},{explanation}";
            var normalizedOutput = await _normalizer.NormalizeAsync("NormalizerAgent", inputForNormalizer);

            var parts = normalizedOutput.Split(',', 3, StringSplitOptions.TrimEntries);

            var item = new ItemResult
            {
                ServiceName = parts.Length > 0 ? parts[0] : "Desconhecido",
                ServiceTime = parts.Length > 1 ? parts[1] : "Desconhecido",
                ServiceDescription = parts.Length > 2 ? parts[2] : string.Empty
            };

            var json = JsonSerializer.Serialize(item);

            // 4️⃣ NOVO: resposta humanizada
            var finalResponse = await _responseAgent.GenerateAsync("ResponseAgent", json);

            return finalResponse;
        }
    }
}