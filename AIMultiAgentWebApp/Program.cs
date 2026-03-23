using AIMultiAgentWebApp.Agents;
using AIMultiAgentWebApp.Agents.AIMultiAgentWebApp.Services;
using AIMultiAgentWebApp.Components;
using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Services;
using Microsoft.SemanticKernel;
using MudBlazor.Services;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Serviços MudBlazor e Razor Components
        builder.Services.AddMudServices();
        builder.Services.AddRazorComponents()
                        .AddInteractiveServerComponents();

        // Configuração e logging
        builder.Services.AddOptions();
        builder.Services.AddLogging();

        // -----------------------------
        // 1️⃣ AgentFactory singleton
        // -----------------------------
        builder.Services.AddSingleton<IAgentFactory>(sp =>
            new AgentFactory(Path.Combine(builder.Environment.ContentRootPath, @"Agents\Definitions"))
        );

        // -----------------------------
        // 2️⃣ HttpClient para OpenAI
        // -----------------------------
        if (!builder.Environment.IsDevelopment())
        {
            builder.Services.AddHttpClient("openai", c => c.Timeout = TimeSpan.FromMinutes(10));
        }

        // -----------------------------
        // 3️⃣ Kernel único via DI
        // -----------------------------
        builder.Services.AddScoped<Kernel>(sp =>
        {
            var kernelBuilder = Kernel.CreateBuilder();

            if (builder.Environment.IsDevelopment())
            {
                kernelBuilder.AddOllamaChatCompletion(
                    modelId: "llama3",
                    endpoint: new Uri("http://localhost:11434")
                );
            }
            else
            {
                var apiKey = builder.Configuration["OpenAI:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                    throw new Exception("OpenAI API Key not configured.");

                var httpClient = sp.GetRequiredService<IHttpClientFactory>()
                                   .CreateClient("openai");

                kernelBuilder.AddOpenAIChatCompletion(
                    modelId: "gpt-4.1-mini",
                    apiKey: apiKey,
                    httpClient: httpClient
                );
            }

            return kernelBuilder.Build();
        });

        // -----------------------------
        // 4️⃣ LLM Services
        // -----------------------------
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddScoped<ILLMService, OllamaLLMService>();
        }
        else
        {
            builder.Services.AddScoped<ILLMService, OpenAILLMService>();
        }

        // -----------------------------
        // 5️⃣ Agentes e Orchestrator
        // -----------------------------
        builder.Services.AddScoped<IAnalyzerAgent, AnalyzerAgent>();
        builder.Services.AddScoped<INormalizerAgent, NormalizerAgent>();
        builder.Services.AddScoped<IMCPService, MCPService>();
        builder.Services.AddScoped<IResponseAgent, ResponseAgent>();

        // Register OrchestratorService
        builder.Services.AddScoped<OrchestratorService>();

        // LLM services
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddScoped<ILLMService, OllamaLLMService>();
        }
        else
        {
            builder.Services.AddScoped<ILLMService, OpenAILLMService>();
        }

        // -----------------------------
        // 6️⃣ Build e pipeline HTTP
        // -----------------------------
        var app = builder.Build();
        app.UseRequestLocalization("pt-BR");

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }
        else
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseAntiforgery();

        app.MapRazorComponents<App>()
           .AddInteractiveServerRenderMode();

        app.Run();
    }
}