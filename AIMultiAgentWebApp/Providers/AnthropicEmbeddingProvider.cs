using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Providers;

/// <summary>
/// Provider baseado no Anthropic Claude para gerar representações vetoriais (embeddings aproximados)
/// usando transformação semântica via LLM.
/// </summary>
/// <remarks>
/// Este provider não usa embeddings nativos (como OpenAI),
/// mas sim gera uma representação vetorial simulada a partir de Claude.
/// </remarks>
public class AnthropicEmbeddingProvider : IEmbeddingProvider
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public AnthropicEmbeddingProvider(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["Anthropic:ApiKey"];
        _model = config["Anthropic:Model"] ?? "claude-haiku-4-5";
    }

    /// <summary>
    /// Gera um vetor de embedding (simulado) usando Claude.
    /// </summary>
    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        var request = new
        {
            model = _model,
            max_tokens = 1,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content =
                        "Gere um vetor numérico de embedding para o seguinte texto.\n" +
                        "Responda APENAS com uma lista de números separados por vírgula.\n\n" +
                        $"Texto: {text}"
                }
            }
        };

        using var message = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages")
        {
            Content = JsonContent.Create(request)
        };

        message.Headers.Add("x-api-key", _apiKey);
        message.Headers.Add("anthropic-version", "2023-06-01");

        var response = await _http.SendAsync(message);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AnthropicResponse>();

        var content = result?.content?[0]?.text ?? "";

        return ParseVector(content);
    }

    /// <summary>
    /// Converte resposta textual em vetor float[].
    /// </summary>
    private float[] ParseVector(string text)
    {
        return text
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x =>
            {
                float.TryParse(x.Trim(), out var value);
                return value;
            })
            .ToArray();
    }

    private class AnthropicResponse
    {
        public AnthropicContent[] content { get; set; }
    }

    private class AnthropicContent
    {
        public string text { get; set; }
    }
}