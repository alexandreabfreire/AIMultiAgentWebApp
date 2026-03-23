namespace AIMultiAgentWebApp.Agents
{
    public interface IAgentFactory
    {
        /// <summary>
        /// Retorna as instruções (system prompt) de um agente
        /// </summary>
        /// <param name="agentName">Nome do agente (.md correspondente)</param>
        /// <returns>Texto do agente</returns>
        string CreateInstructions(string agentName);
    }
}
