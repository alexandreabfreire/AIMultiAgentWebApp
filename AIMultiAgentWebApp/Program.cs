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
        // 2️⃣ HttpClient global
        // -----------------------------
        builder.Services.AddHttpClient();

        // -----------------------------
        // 3️⃣ Kernel único via DI
        // -----------------------------
        builder.Services.AddScoped<Kernel>(sp =>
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
        // 4️⃣ Lista de serviços do hotel
        // -----------------------------
        builder.Services.AddSingleton<List<HotelService>>(sp => new List<HotelService>
        {
            new HotelService { Name = "Spa", Description = "Serviço de spa e massagem", Hours = "10:00-20:00" },
            new HotelService { Name = "Restaurante", Description = "Restaurante com buffet variado", Hours = "07:00-22:00" },
            new HotelService { Name = "Piscina", Description = "Piscina coberta" },
            new HotelService { Name = "Academia", Description = "Equipamentos de ginástica" }
        });

        // -----------------------------
        // 5️⃣ EmbeddingProvider (Ollama dev / OpenAI prod)
        // -----------------------------
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddHttpClient("ollama", c =>
            {
                c.Timeout = TimeSpan.FromMinutes(10); // define 5 minutos de timeout
            });
            builder.Services.AddScoped<IEmbeddingProvider, OllamaEmbeddingProvider>(sp =>
            {
                var http = sp.GetRequiredService<HttpClient>();
                return new OllamaEmbeddingProvider(http, "embeddinggemma"); // <- aqui
            });
        }
        else
        {
            builder.Services.AddHttpClient<OpenAIEmbeddingProvider>("openai", c =>
            {
                c.Timeout = TimeSpan.FromMinutes(2);
            });
            builder.Services.AddScoped<IEmbeddingProvider>(sp =>
                sp.GetRequiredService<OpenAIEmbeddingProvider>());
        }

        // -----------------------------
        // 6️⃣ EmbeddingService
        // -----------------------------
        builder.Services.AddScoped<IEmbeddingService>(sp =>
        {
            var provider = sp.GetRequiredService<IEmbeddingProvider>();
            var services = sp.GetRequiredService<List<HotelService>>();
            var embeddingService = new EmbeddingService(provider, services);
            _ = embeddingService.InitializeAsync(); // rodando em background
            return embeddingService;
        });

        // -----------------------------
        // 7️⃣ MCPService
        // -----------------------------
        builder.Services.AddScoped<IMCPService, MCPService>();

        // -----------------------------
        // Agentes
        // -----------------------------
        builder.Services.AddScoped<IContextualizerAgent, ContextualizerAgent>();
        builder.Services.AddScoped<IResponseGeneratorAgent, ResponseGeneratorAgent>();

        // -----------------------------
        // Memory
        // -----------------------------
        builder.Services.AddSingleton<IMemoryService, MemoryService>();

        // -----------------------------
        // 9LLM Services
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
        // 🔟 OrchestratorService
        // -----------------------------
        builder.Services.AddScoped<OrchestratorService>();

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

//using AIMultiAgentWebApp.Agents;
//using AIMultiAgentWebApp.Agents.AIMultiAgentWebApp.Services;
//using AIMultiAgentWebApp.Components;
//using AIMultiAgentWebApp.Interfaces;
//using AIMultiAgentWebApp.Models;
//using AIMultiAgentWebApp.Providers;
//using AIMultiAgentWebApp.Services;
//using Microsoft.SemanticKernel;
//using MudBlazor.Services;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        var builder = WebApplication.CreateBuilder(args);

//        // Serviços MudBlazor e Razor Components
//        builder.Services.AddMudServices();
//        builder.Services.AddRazorComponents()
//                        .AddInteractiveServerComponents();

//        // Configuração e logging
//        builder.Services.AddOptions();
//        builder.Services.AddLogging();

//        // -----------------------------
//        // 1️⃣ AgentFactory singleton
//        // -----------------------------
//        builder.Services.AddSingleton<IAgentFactory>(sp =>
//            new AgentFactory(Path.Combine(builder.Environment.ContentRootPath, @"Agents\Definitions"))
//        );

//        // -----------------------------
//        // 2️⃣ HttpClient para OpenAI
//        // -----------------------------
//        if (!builder.Environment.IsDevelopment())
//        {
//            builder.Services.AddHttpClient("openai", c => c.Timeout = TimeSpan.FromMinutes(10));
//        }

//        // -----------------------------
//        // 3️⃣ Kernel único via DI
//        // -----------------------------
//        builder.Services.AddScoped<Kernel>(sp =>
//        {
//            var kernelBuilder = Kernel.CreateBuilder();

//            if (builder.Environment.IsDevelopment())
//            {
//                kernelBuilder.AddOllamaChatCompletion(
//                    modelId: "llama3",
//                    endpoint: new Uri("http://localhost:11434")
//                );
//            }
//            else
//            {
//                var apiKey = builder.Configuration["OpenAI:ApiKey"];
//                if (string.IsNullOrEmpty(apiKey))
//                    throw new Exception("OpenAI API Key not configured.");

//                var httpClient = sp.GetRequiredService<IHttpClientFactory>()
//                                   .CreateClient("openai");

//                kernelBuilder.AddOpenAIChatCompletion(
//                    modelId: "gpt-4.1-mini",
//                    apiKey: apiKey,
//                    httpClient: httpClient
//                );
//            }

//            return kernelBuilder.Build();
//        });

//        // -----------------------------
//        // 4️⃣ LLM Services
//        // -----------------------------
//        if (builder.Environment.IsDevelopment())
//        {
//            builder.Services.AddScoped<ILLMService, OllamaLLMService>();
//        }
//        else
//        {
//            builder.Services.AddScoped<ILLMService, OpenAILLMService>();
//        }

//        // -----------------------------
//        // 5️⃣ Agentes e Orchestrator
//        // -----------------------------
//        builder.Services.AddScoped<IMCPService, MCPService>();

//        // Register OrchestratorService
//        builder.Services.AddScoped<OrchestratorService>();

//        // -----------------------------
//        // 7️⃣ Lista de serviços do hotel
//        // -----------------------------
//        var hotelServices = new List<HotelService>
//        {
//            new HotelService { Name = "Spa", Description = "Serviço de spa e massagem", Hours = "10:00-20:00" },
//            new HotelService { Name = "Restaurante", Description = "Restaurante com buffet variado", Hours = "07:00-22:00" },
//            new HotelService { Name = "Piscina", Description = "Piscina coberta" },
//            new HotelService { Name = "Academia", Description = "Equipamentos de ginástica" }
//            // Adicione outros serviços aqui
//        };

//        builder.Services.AddHttpClient();
//        // -----------------------------
//        // 8️⃣ EmbeddingProvider (Ollama dev / OpenAI prod)
//        // -----------------------------
//        if (builder.Environment.IsDevelopment())
//        {
//            builder.Services.AddScoped<IEmbeddingProvider, OllamaEmbeddingProvider>();
//        }
//        else
//        {
//            builder.Services.AddHttpClient<OpenAIEmbeddingProvider>("openai", c =>
//            {
//                c.Timeout = TimeSpan.FromMinutes(2);
//            });

//            builder.Services.AddScoped<IEmbeddingProvider>(sp =>
//                sp.GetRequiredService<OpenAIEmbeddingProvider>());
//        }

//        // -----------------------------
//        // 9️⃣ EmbeddingService
//        // -----------------------------
//        builder.Services.AddScoped(sp =>
//        {
//            var provider = sp.GetRequiredService<IEmbeddingProvider>();
//            var embeddingService = new EmbeddingService(provider, hotelServices);
//            embeddingService.InitializeAsync().GetAwaiter().GetResult(); // pré-calcula embeddings
//            return embeddingService;
//        });

//        // -----------------------------
//        // 🔟 Agentes
//        // -----------------------------
//        builder.Services.AddScoped<IContextualizerAgent, ContextualizerAgent>();
//        builder.Services.AddScoped<IResponseGeneratorAgent, ResponseGeneratorAgent>();
//        builder.Services.AddScoped<IMCPService, MCPService>();
//        builder.Services.AddScoped<OrchestratorService>();

//        // -----------------------------
//        // 6️⃣ Build e pipeline HTTP
//        // -----------------------------
//        var app = builder.Build();
//        app.UseRequestLocalization("pt-BR");

//        if (!app.Environment.IsDevelopment())
//        {
//            app.UseExceptionHandler("/Error");
//            app.UseHsts();
//        }
//        else
//        {
//            app.UseDeveloperExceptionPage();
//        }

//        app.UseHttpsRedirection();
//        app.UseStaticFiles();
//        app.UseAntiforgery();

//        app.MapRazorComponents<App>()
//           .AddInteractiveServerRenderMode();

//        app.Run();
//    }
//}