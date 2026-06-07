using AIMultiAgentWebApp.Agents;
using AIMultiAgentWebApp.Agents.AIMultiAgentWebApp.Services;
using AIMultiAgentWebApp.Components;
using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;
using AIMultiAgentWebApp.Providers;
using AIMultiAgentWebApp.Services;
using Microsoft.SemanticKernel;
using MudBlazor.Services;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // =====================================================
        // UI
        // =====================================================
        builder.Services.AddMudServices();
        builder.Services.AddRazorComponents()
                        .AddInteractiveServerComponents();

        builder.Services.AddOptions();
        builder.Services.AddLogging();

        // =====================================================
        // AgentFactory (system prompts .md)
        // =====================================================
        builder.Services.AddSingleton<IAgentFactory>(sp =>
            new AgentFactory(
                Path.Combine(builder.Environment.ContentRootPath, @"Agents\Definitions"))
        );

        // =====================================================
        // HttpClient
        // =====================================================
        builder.Services.AddHttpClient();


        // =====================================================
        // Kernel (Ollama / OpenAI)
        // =====================================================
        builder.Services.AddSingleton<Kernel>(sp =>
        {
            var kernelBuilder = Kernel.CreateBuilder();

            if (builder.Environment.IsDevelopment())
            {
                kernelBuilder.AddOllamaChatCompletion(
                    modelId: "phi3",
                    endpoint: new Uri("http://localhost:11434")
                );
            }
            else
            {
                var apiKey = builder.Configuration["OpenAI:ApiKey"];
                if (string.IsNullOrWhiteSpace(apiKey))
                    throw new Exception("OpenAI API Key not configured.");

                var httpClient = sp.GetRequiredService<IHttpClientFactory>()
                                   .CreateClient("openai");

                var model = builder.Configuration["OpenAI:Model"];

                kernelBuilder.AddOpenAIChatCompletion(
                    modelId: model!,
                    apiKey: apiKey,
                    httpClient: httpClient
                );
            }

            return kernelBuilder.Build();
        });

        // =====================================================
        // BASE DE CONHECIMENTO (RAG DOCUMENTS)
        // =====================================================
        builder.Services.AddSingleton<List<HotelServiceDocument>>(sp => new()
        {
            new HotelServiceDocument
            {
                Id = "spa",
                ServiceName = "Spa",
                Content = "Spa do hotel com massagens relaxantes, terapias e tratamentos estéticos. Funcionamento das 10:00 às 20:00.",
                Tags = new() { "bem-estar", "relaxamento", "massagem" }
            },

            new HotelServiceDocument
            {
                Id = "restaurante",
                ServiceName = "Restaurante",
                Content = "Restaurante com buffet internacional e à la carte. Café da manhã das 07:00 às 10:30. Almoço e jantar até 22:00.",
                Tags = new() { "alimentação", "buffet", "refeição" }
            },

            new HotelServiceDocument
            {
                Id = "piscina",
                ServiceName = "Piscina",
                Content = "Piscina coberta aquecida disponível para hóspedes. Funcionamento das 08:00 às 22:00.",
                Tags = new() { "lazer", "água", "relaxamento" }
            },

            new HotelServiceDocument
            {
                Id = "academia",
                ServiceName = "Academia",
                Content = "Academia equipada com esteiras, pesos e máquinas modernas. Funcionamento 24 horas.",
                Tags = new() { "fitness", "exercício", "saúde" }
            }
        });

        // =====================================================
        // EMBEDDINGS PROVIDER
        // =====================================================
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddHttpClient("ollama-embedding", c =>
            {
                c.Timeout = TimeSpan.FromMinutes(10);
            });

            builder.Services.AddScoped<IEmbeddingProvider>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var http = factory.CreateClient("ollama-embedding");

                return new OllamaEmbeddingProvider(http, "embeddinggemma");
            });
        }
        else
        {
            builder.Services.AddHttpClient("openai-embedding", c =>
            {
                c.Timeout = TimeSpan.FromMinutes(2);
            });

            builder.Services.AddScoped<IEmbeddingProvider>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var http = factory.CreateClient("openai-embedding");

                return new OpenAIEmbeddingProvider(http, sp.GetRequiredService<IConfiguration>());
            });
        }

        // =====================================================
        // CORE RAG SERVICES
        // =====================================================
        builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();
        builder.Services.AddScoped<IRagIndexer, RagIndexer>();
        builder.Services.AddScoped<IRagRetrieverAgent, RagRetrieverAgent>();

        // =====================================================
        // AGENTS
        // =====================================================
        builder.Services.AddScoped<IResponseGeneratorAgent, ResponseGeneratorAgent>();

        // =====================================================
        // MEMORY
        // =====================================================
        builder.Services.AddSingleton<IMemoryService, MemoryService>();

        // =====================================================
        // LLM SERVICE (Ollama / OpenAI)
        // =====================================================
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddScoped<ILLMService, OllamaLLMService>();
        }
        else
        {
            builder.Services.AddScoped<ILLMService, OpenAILLMService>();
        }

        // =====================================================
        // ORCHESTRATOR
        // =====================================================
        builder.Services.AddScoped<OrchestratorService>();

        var app = builder.Build();

        // =====================================================
        // PIPELINE HTTP
        // =====================================================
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

        // =====================================================
        // RAG INDEXATION (STARTUP BOOTSTRAP)
        // =====================================================
        using (var scope = app.Services.CreateScope())
        {
            var indexer = scope.ServiceProvider.GetRequiredService<IRagIndexer>();
            var documents = scope.ServiceProvider.GetRequiredService<List<HotelServiceDocument>>();

            foreach (var doc in documents)
            {
                indexer.IndexAsync(doc)
                       .GetAwaiter()
                       .GetResult();
            }
        }

        app.Run();
    }
}