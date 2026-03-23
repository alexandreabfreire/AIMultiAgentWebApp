using System;
using System.IO;

namespace AIMultiAgentWebApp.Services
{
    /// <summary>
    /// Provides functionality to load prompt templates from files for AI agents.
    /// </summary>
    public class PromptLoader
    {
        private readonly string _basePath;

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptLoader"/> class with the specified base path.
        /// </summary>
        /// <param name="basePath">The base directory path where prompt files are stored.</param>
        public PromptLoader(string basePath)
        {
            _basePath = basePath;
        }

        /// <summary>
        /// Loads the content of a prompt file as a UTF-8 string.
        /// </summary>
        /// <param name="promptFileName">The file name of the prompt to load.</param>
        /// <returns>The content of the prompt file as a string.</returns>
        /// <exception cref="FileNotFoundException">Thrown if the specified prompt file does not exist.</exception>
        public string Load(string promptFileName)
        {
            var path = Path.Combine(_basePath, promptFileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Prompt file not found: {path}");

            var template = File.ReadAllText(path, System.Text.Encoding.UTF8);

            return System.Text.Encoding.UTF8.GetString(System.Text.Encoding.UTF8.GetBytes(template));
        }
    }
}