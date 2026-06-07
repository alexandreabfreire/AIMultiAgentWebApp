using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Agents;

public class ResponseGeneratorAgent : IResponseGeneratorAgent
{
    private readonly ILLMService _llmService;
    private readonly IAgentFactory _agentFactory;

    public ResponseGeneratorAgent(
        ILLMService llmService,
        IAgentFactory agentFactory)
    {
        _llmService = llmService;
        _agentFactory = agentFactory;
    }

    public async Task<string> ExecuteAsync(
        string userInput,
        IReadOnlyList<HotelServiceDocument> context,
        IReadOnlyList<(string Role, string Content)> history)
    {
        // 1️⃣ SYSTEM PROMPT (identidade do agente)
        var systemPrompt = _agentFactory.CreateInstructions("response-generator");

        // 2️⃣ CONTEXTO DO RAG
        var ragContext = string.Join("\n\n",
            context.Select(c =>
                $"Service: {c.ServiceName}\n{c.Content}"));

        // 3️⃣ HISTÓRICO DA CONVERSA
        var conversation = string.Join("\n",
            history.Select(h => $"{h.Role}: {h.Content}"));

        // 4️⃣ PROMPT FINAL (único input da LLM)
        var prompt = $"""
{systemPrompt}

---

## HISTÓRICO DA CONVERSA
{conversation}

---

## CONHECIMENTO DO HOTEL (RAG)
{ragContext}

---

## PERGUNTA DO USUÁRIO
{userInput}

---

Responda seguindo as regras do system prompt.
""";

        // 5️⃣ CHAMADA DA LLM (Ollama ou Anthropic)
        return await _llmService.GenerateTextAsync(
            "response-generator",
            prompt);
    }
}