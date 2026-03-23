using AIMultiAgentWebApp.Helpers;
using AIMultiAgentWebApp.Interfaces;
using System.Globalization;
using System.Text;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Provides a service for verifying the existence of hotel services 
    /// using a local in-memory dictionary and simple semantic similarity.
    /// Implements <see cref="IMCPService"/> for integration with the multi-agent orchestration.
    /// </summary>
    public class MCPService : IMCPService
    {
        /// <summary>
        /// Dictionary of hotel services: key = service name, value = availability schedule.
        /// </summary>
        private readonly Dictionary<string, string> _hotelServices = new()
        {
            { "forrar cama", "08:00-22:00" },
            { "entrega de comida", "24 horas" },
            { "limpeza de quarto", "09:00-18:00" }
        };

        /// <summary>
        /// Normalizes input text by removing diacritics and converting to lowercase.
        /// </summary>
        /// <param name="text">The text to normalize.</param>
        /// <returns>A normalized string suitable for comparison.</returns>
        private static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            text = text.ToLowerInvariant();
            text = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in text)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Checks if a requested service exists in the hotel's internal catalog.
        /// Returns the canonical service name and availability schedule if found.
        /// </summary>
        /// <param name="userInput">The user-provided service query.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><description><c>exists</c>: true if the service exists, false otherwise</description></item>
        /// <item><description><c>serviceName</c>: canonical name of the service if found</description></item>
        /// <item><description><c>schedule</c>: service availability or "does not exist"</description></item>
        /// </list>
        /// </returns>
        public Task<(bool exists, string serviceName, string schedule)> CheckServiceAsync(string userInput)
        {
            userInput = Normalize(userInput);

            // Simple synonym mapping
            if (userInput.Contains("arrumar cama"))
                userInput = userInput.Replace("arrumar cama", "forrar cama");

            string bestMatch = null;
            double bestScore = 0;

            // Iterate over registered services and compute similarity
            foreach (var kvp in _hotelServices)
            {
                double score = TextVectorHelper.CosineSimilarity(
                    TextVectorHelper.ToVector(userInput),
                    TextVectorHelper.ToVector(kvp.Key)
                );

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMatch = kvp.Key; // pick original dictionary key
                }
            }

            if (bestScore >= 0.4) // adjustable threshold
            {
                return Task.FromResult((true, bestMatch, _hotelServices[bestMatch]));
            }
            else
            {
                return Task.FromResult((false, string.Empty, "does not exist"));
            }
        }
    }
}

//using AIMultiAgentWebApp.Helpers;
//using AIMultiAgentWebApp.Interfaces;
//using System.Globalization;
//using System.Text;

//namespace AIMultiAgentWebApp.Services
//{
//    public class MCPService : IMCPService
//    {
//        // Dicionário de serviços do hotel: chave = nome do serviço, valor = horário
//        private readonly Dictionary<string, string> _hotelServices = new()
//        {
//            { "forrar cama", "08:00-22:00" },
//            { "entrega de comida", "24 horas" },
//            { "limpeza de quarto", "09:00-18:00" }
//        };

//        // Normaliza o texto: remove acentos, minúsculas
//        private static string Normalize(string text)
//        {
//            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

//            text = text.ToLowerInvariant();
//            text = text.Normalize(NormalizationForm.FormD);
//            var sb = new StringBuilder();
//            foreach (var c in text)
//            {
//                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
//                    sb.Append(c);
//            }
//            return sb.ToString();
//        }

//        // Verifica se o serviço existe e retorna o nome cadastrado + horário
//        public Task<(bool exists, string serviceName, string schedule)> CheckServiceAsync(string userInput)
//        {
//            userInput = Normalize(userInput);

//            // Mapeamento de sinônimos simples
//            if (userInput.Contains("arrumar cama"))
//                userInput = userInput.Replace("arrumar cama", "forrar cama");

//            string bestMatch = null;
//            double bestScore = 0;

//            // Percorre os serviços cadastrados e calcula similaridade
//            foreach (var kvp in _hotelServices)
//            {
//                double score = TextVectorHelper.CosineSimilarity(
//                    TextVectorHelper.ToVector(userInput),
//                    TextVectorHelper.ToVector(kvp.Key)
//                );

//                if (score > bestScore)
//                {
//                    bestScore = score;
//                    bestMatch = kvp.Key; // <- pega a chave original do dicionário
//                }
//            }

//            if (bestScore >= 0.4) // threshold ajustável
//            {
//                return Task.FromResult((true, bestMatch, _hotelServices[bestMatch]));
//            }
//            else
//            {
//                return Task.FromResult((false, "", "não existe"));
//            }
//        }
//    }
//}