using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Agents
{
    public class ContextualizerAgent : IContextualizerAgent
    {
        private readonly ILLMService _llmService;

        public ContextualizerAgent(ILLMService llmService)
        {
            _llmService = llmService;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            return await _llmService.GenerateTextAsync("contextualizer", input);
        }
    }
}
