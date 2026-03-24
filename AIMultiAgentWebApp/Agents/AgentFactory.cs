using AIMultiAgentWebApp.Interfaces;
using System.Text;

namespace AIMultiAgentWebApp.Agents
{

    namespace AIMultiAgentWebApp.Services
    {
        public class AgentFactory : IAgentFactory
        {
            private readonly string _agentsPath;

            public AgentFactory(string agentsPath)
            {
                if (string.IsNullOrWhiteSpace(agentsPath))
                    throw new ArgumentNullException(nameof(agentsPath));

                _agentsPath = agentsPath;
            }

            public string CreateInstructions(string agentName)
            {
                if (string.IsNullOrWhiteSpace(agentName))
                    throw new ArgumentNullException(nameof(agentName));

                var filePath = Path.Combine(_agentsPath, $"{agentName}.md");

                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Agent file not found: {filePath}");

                return File.ReadAllText(filePath, Encoding.UTF8);
            }
        }
    }
}
