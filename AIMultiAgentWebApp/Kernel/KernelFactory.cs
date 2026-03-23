namespace AIMultiAgentWebApp.Kernel
{
    using Microsoft.SemanticKernel;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Configuration;

    public static class KernelFactory
    {
        public static Kernel Create(IConfiguration config, IHostEnvironment env)
        {
            var builder = Kernel.CreateBuilder();

            if (env.IsDevelopment())
            {
                // Ollama local para desenvolvimento
                builder.AddOllamaChatCompletion(
                    modelId: "llama3",
                    endpoint: new Uri("http://localhost:11434")
                );
            }
            else
            {
                // OpenAI em produção
                builder.AddOpenAIChatCompletion(
                    modelId: "gpt-4.1-mini",
                    apiKey: config["OpenAI:ApiKey"]
                );
            }

            return builder.Build();
        }
    }
}
