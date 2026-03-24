using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Agents
{
    using System.Threading.Tasks;

    public class ResponseGeneratorAgent : IResponseGeneratorAgent
    {
        private readonly ILLMService _llmService;

        public ResponseGeneratorAgent(ILLMService llmService)
        {
            _llmService = llmService;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            // Chama seu serviço LLM, que usa Semantic Kernel e Ollama
            return await _llmService.GenerateTextAsync("response-generator", input);
        }
    }
}
