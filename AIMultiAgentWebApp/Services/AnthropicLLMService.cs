using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Services;

/// <summary>
/// Implementação de ILLMService usando Anthropic Claude.
/// Mantém compatibilidade com sistema de agentes baseado em prompts (.md).
/// </summary>
public class AnthropicLLMService : ILLMService
{
    private readonly HttpClient _http;
    private readonly IAgentFactory _agentFactory;
    private readonly string _apiKey;
    private readonly string _model;

    public AnthropicLLMService(
        IHttpClientFactory httpFactory,
        IConfiguration config,
        IAgentFactory agentFactory)
    {
        _http = httpFactory.CreateClient("anthropic");
        _agentFactory = agentFactory;

        _apiKey = config["Anthropic:ApiKey"];
        _model = config["Anthropic:Model"] ?? "claude-haiku-4-5";
    }

    public async Task<string> GenerateTextAsync(
        string agentName,
        string userInput,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(agentName))
            throw new ArgumentException("Agent name cannot be empty.", nameof(agentName));

        if (string.IsNullOrWhiteSpace(userInput))
            return string.Empty;

        // 1️⃣ Load agent instructions (.md)
        var instructions = _agentFactory.CreateInstructions(agentName);

        // 2️⃣ Build prompt (Anthropic format)
        var fullPrompt =
$"""
{instructions}

--- INPUT ---
{userInput}
""";

        var request = new
        {
            model = _model,
            max_tokens = 1024,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = fullPrompt
                }
            }
        };

        using var message = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages")
        {
            Content = JsonContent.Create(request)
        };

        message.Headers.Add("x-api-key", _apiKey);
        message.Headers.Add("anthropic-version", "2023-06-01");

        var response = await _http.SendAsync(message, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AnthropicResponse>(cancellationToken: cancellationToken);

        return result?.content?[0]?.text ?? string.Empty;
    }

    // =====================================================
    // DTOs
    // =====================================================
    private class AnthropicResponse
    {
        public AnthropicContent[] content { get; set; }
    }

    private class AnthropicContent
    {
        public string text { get; set; }
    }
}