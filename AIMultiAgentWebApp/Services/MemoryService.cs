using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Service responsible for maintaining an in-memory chat history.
    /// </summary>
    /// <remarks>
    /// This service stores messages exchanged with the AI, allowing
    /// context-aware responses by providing historical conversation data.
    /// Messages are kept in memory only for the lifetime of the service instance.
    /// </remarks>
    public class MemoryService : IMemoryService
    {
        private readonly List<ChatMessage> _history = new();

        /// <summary>
        /// Adds a message to the in-memory chat history.
        /// </summary>
        /// <param name="role">
        /// The role of the message sender (e.g., "user" or "assistant").
        /// </param>
        /// <param name="content">
        /// The text content of the message.
        /// </param>
        public void AddMessage(string role, string content)
        {
            _history.Add(new ChatMessage
            {
                Role = role,
                Content = content
            });
        }

        /// <summary>
        /// Retrieves the full chat history.
        /// </summary>
        /// <returns>
        /// A list of <see cref="ChatMessage"/> containing all messages added so far.
        /// </returns>
        public List<ChatMessage> GetHistory()
        {
            return _history;
        }
    }
}