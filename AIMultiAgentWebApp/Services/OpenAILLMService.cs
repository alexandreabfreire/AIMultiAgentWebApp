using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Services
{
    using Microsoft.SemanticKernel;
    using Microsoft.SemanticKernel.ChatCompletion;
    /// <summary>
    /// Provides a concrete implementation of <see cref="ILLMService"/> using OpenAI via Microsoft Semantic Kernel.
    /// This service generates text responses based on agent-specific prompts (.md) and user input.
    /// </summary>
    public class OpenAILLMService : ILLMService
    {
        private readonly IChatCompletionService _chatService;
        private readonly IAgentFactory _agentFactory;
        private readonly string _model;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAILLMService"/> class.
        /// </summary>
        /// <param name="kernel">The Semantic Kernel instance used to access the chat completion service.</param>
        /// <param name="agentFactory">The factory used to create agent-specific instructions.</param>
        /// <param name="config">The configuration object to retrieve OpenAI settings.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="kernel"/> or <paramref name="agentFactory"/> is null.
        /// </exception>
        private readonly IConfiguration _config;

        public OpenAILLMService(Kernel kernel, IAgentFactory agentFactory, IConfiguration config)
        {
            if (kernel == null) throw new ArgumentNullException(nameof(kernel));

            _chatService = kernel.GetRequiredService<IChatCompletionService>();
            _agentFactory = agentFactory ?? throw new ArgumentNullException(nameof(agentFactory));

            _config = config;
            _model = _config["OpenAI:Model"]!;
        }

        /// <summary>
        /// Generates text output from the LLM based on agent instructions and user input.
        /// </summary>
        /// <param name="agentName">The name of the agent, used to load the corresponding prompt (.md).</param>
        /// <param name="userInput">The input string from the user.</param>
        /// <param name="cancellationToken">Optional token to cancel the asynchronous operation.</param>
        /// <returns>
        /// A string containing the generated response from the LLM, or an empty string if the input is null or whitespace.
        /// </returns>
        /// <exception cref="ArgumentException">Thrown if <paramref name="agentName"/> is null, empty, or whitespace.</exception>
        public async Task<string> GenerateTextAsync(
            string agentName,
            string userInput,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(agentName))
                throw new ArgumentException("Agent name cannot be empty.", nameof(agentName));

            if (string.IsNullOrWhiteSpace(userInput))
                return string.Empty;

            // 1️⃣ Load agent instructions (.md) via AgentFactory
            var instructions = _agentFactory.CreateInstructions(agentName);

            // 2️⃣ Create temporary chat history
            var chat = new ChatHistory();
            chat.AddSystemMessage(instructions);  // agent rules
            chat.AddUserMessage(userInput);       // user input

            // 3️⃣ Call LLM via Semantic Kernel
            var result = await _chatService.GetChatMessageContentAsync(
                chat,
                cancellationToken: cancellationToken
            );

            // 4️⃣ Return final content
            return result.Content ?? string.Empty;
        }
    }
}