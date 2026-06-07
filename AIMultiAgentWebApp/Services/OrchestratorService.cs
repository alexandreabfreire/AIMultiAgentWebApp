using AIMultiAgentWebApp.Interfaces;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Orquestrador RAG.
    /// Responsável apenas por coordenar memória e recuperação de contexto.
    /// NÃO monta prompt.
    /// </summary>
    public class OrchestratorService
    {
        private readonly IRagRetrieverAgent _retriever;
        private readonly IResponseGeneratorAgent _responseAgent;
        private readonly IMemoryService _memory;

        public OrchestratorService(
            IRagRetrieverAgent retriever,
            IResponseGeneratorAgent responseAgent,
            IMemoryService memory)
        {
            _retriever = retriever;
            _responseAgent = responseAgent;
            _memory = memory;
        }

        public async Task<string> ExecuteAsync(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                throw new ArgumentException("User input cannot be empty.", nameof(userInput));

            // 1️⃣ histórico da conversa
            var history = _memory.GetHistory()
                                 .TakeLast(2)
                                 .ToList();

            // 2️⃣ salva mensagem do usuário
            _memory.AddMessage("user", userInput);

            // 3️⃣ RAG - busca conhecimento do hotel
            var docs = await _retriever.RetrieveAsync(userInput, topK: 5);

            if (docs.Count == 0)
                return "Não encontrei informações sobre os serviços do hotel.";

            // 4️⃣ delega TUDO para o ResponseGenerator
            var response = await _responseAgent.ExecuteAsync(
                userInput,
                docs,
                history);

            // 5️⃣ salva resposta
            _memory.AddMessage("assistant", response);

            return response;
        }
    }
}