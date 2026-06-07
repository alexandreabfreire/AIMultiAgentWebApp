using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Services;

/// <summary>
/// Serviço de memória em tempo de execução para manter histórico da conversa.
/// Armazena mensagens como tuplas (Role, Content).
/// </summary>
public class MemoryService : IMemoryService
{
    private readonly List<(string Role, string Content)> _messages = new();

    /// <summary>
    /// Adiciona uma nova mensagem ao histórico da conversa.
    /// </summary>
    /// <param name="role">Quem enviou a mensagem (user ou assistant).</param>
    /// <param name="content">Conteúdo da mensagem.</param>
    public void AddMessage(string role, string content)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Role não pode ser vazia.", nameof(role));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content não pode ser vazio.", nameof(content));

        _messages.Add((role, content));
    }

    /// <summary>
    /// Retorna todo o histórico da conversa.
    /// </summary>
    public IReadOnlyList<(string Role, string Content)> GetHistory()
    {
        return _messages.ToList();
    }
}