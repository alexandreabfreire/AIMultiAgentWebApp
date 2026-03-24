using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Service responsible for querying the local list of hotel services
    /// to verify existence, official name, and availability schedule.
    /// </summary>
    /// <remarks>
    /// This implementation acts as a lightweight Model Context Protocol (MCP) service,
    /// providing synchronous lookups for hotel service metadata.
    /// </remarks>
    public class MCPService : IMCPService
    {
        private readonly List<HotelService> _services;

        /// <summary>
        /// Initializes a new instance of the <see cref="MCPService"/> class.
        /// </summary>
        /// <param name="services">A list of hotel services to query against.</param>
        public MCPService(List<HotelService> services)
        {
            _services = services ?? new List<HotelService>();
        }

        /// <summary>
        /// Checks if a hotel service exists and returns its official name and schedule.
        /// </summary>
        /// <param name="serviceName">The name of the service to search for.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><description><c>exists</c> – true if the service is found, false otherwise.</description></item>
        /// <item><description><c>name</c> – the official name of the service (or the input name if not found).</description></item>
        /// <item><description><c>schedule</c> – the availability hours of the service (empty if not found).</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// The search is case-insensitive and matches based on the exact service name.
        /// </remarks>
        public Task<(bool exists, string name, string schedule)> CheckServiceAsync(string serviceName)
        {
            var service = _services
                .FirstOrDefault(s => s.Name.Equals(serviceName, StringComparison.OrdinalIgnoreCase));

            if (service != null)
            {
                return Task.FromResult((true, service.Name, service.Hours));
            }

            return Task.FromResult((false, serviceName, string.Empty));
        }
    }
}