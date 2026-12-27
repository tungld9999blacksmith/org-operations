using System.ClientModel;
using System.Reflection;
using HRM.Platform.Abstractions.AI;
using HRM.Platform.AI.Knowledge;
using HRM.Platform.AI.Llm;
using HRM.Platform.AI.Masking;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace HRM.Platform.AI;

public static class AiHostingExtensions
{
    /// <summary>
    /// Registers AI infrastructure. Call after AddPlatform() (needs the Redis IDistributedCache for the model response cache).
    /// AI telemetry (GenAI spans from M.E.AI, Semantic Kernel, MCP) goes through OpenTelemetry; the collector also forwards it to Langfuse.
    /// <paramref name="toolAssemblies"/>: module assemblies that contain MCP tools ([McpServerToolType]).
    /// </summary>
    public static IHostApplicationBuilder AddHrmAi(this IHostApplicationBuilder builder, params Assembly[] toolAssemblies)
    {
        var section = builder.Configuration.GetSection(AiOptions.SectionName);
        builder.Services.Configure<AiOptions>(section);
        var options = section.Get<AiOptions>() ?? new AiOptions();

        builder.Services.AddSingleton<IDataMasker, RegexDataMasker>();
        builder.Services.AddSingleton<ITextGenerator, ChatClientTextGenerator>();

        if (!options.Enabled)
        {
            return builder;
        }

        var clientOptions = new OpenAIClientOptions { Endpoint = new Uri(options.Endpoint) };
        var credential = new ApiKeyCredential(options.ApiKey);

        // IChatClient: data masking → Redis cache → tool calls → OpenTelemetry (GenAI) → logging → model.
        // Primary model, with fallback and timeout when Ai:FallbackChatModel is configured (ADR-019).
        builder.Services
            .AddChatClient(sp =>
            {
                var primary = new ChatClient(options.ChatModel, credential, clientOptions).AsIChatClient();
                if (string.IsNullOrWhiteSpace(options.FallbackChatModel))
                {
                    return primary;
                }

                var fallback = new ChatClient(options.FallbackChatModel, credential, clientOptions).AsIChatClient();
                return new FallbackChatClient(
                    primary,
                    fallback,
                    options.ChatTimeout,
                    sp.GetRequiredService<ILoggerFactory>().CreateLogger<FallbackChatClient>());
            })
            .Use((inner, sp) => new MaskingChatClient(inner, sp.GetRequiredService<IDataMasker>()))
            .UseDistributedCache()
            .UseFunctionInvocation()
            .UseOpenTelemetry(sourceName: AiTelemetry.SourceName, configure: c => c.EnableSensitiveData = false)
            .UseLogging();

        builder.Services
            .AddEmbeddingGenerator(_ => new EmbeddingClient(options.EmbeddingModel, credential, clientOptions).AsIEmbeddingGenerator())
            .UseDistributedCache()
            .UseOpenTelemetry(sourceName: AiTelemetry.SourceName);

        // Semantic Kernel uses the registered IChatClient; plugins are added by the Assistant module.
        builder.Services.AddKernel();

        // Vector store for RAG: Chroma (dev) or Qdrant (staging, production), behind the same IKnowledgeIndex port.
        if (options.VectorStore.Provider == VectorStoreProvider.Qdrant)
        {
            builder.Services.AddHttpClient<IKnowledgeIndex, QdrantKnowledgeIndex>((sp, http) =>
            {
                var qdrant = sp.GetRequiredService<IOptions<AiOptions>>().Value.VectorStore.Qdrant;
                http.BaseAddress = new Uri(qdrant.Endpoint.TrimEnd('/') + "/");
                if (!string.IsNullOrEmpty(qdrant.ApiKey))
                {
                    http.DefaultRequestHeaders.Add("api-key", qdrant.ApiKey);
                }
            });
        }
        else
        {
            builder.Services.AddHttpClient<IKnowledgeIndex, ChromaKnowledgeIndex>((sp, http) =>
                http.BaseAddress = new Uri(sp.GetRequiredService<IOptions<AiOptions>>().Value.VectorStore.Chroma.Endpoint.TrimEnd('/') + "/"));
        }

        // MCP server: tools in a module slice (file <UseCase>Tool.cs) call the handler again through ISender.
        if (options.Mcp.Enabled)
        {
            var mcp = builder.Services.AddMcpServer().WithHttpTransport();
            foreach (var assembly in toolAssemblies)
            {
                mcp.WithToolsFromAssembly(assembly);
            }
        }

        // A2A (Agent2Agent): publishes the Agent Card (/.well-known/agent-card.json) and the task endpoint for the HRM agent
        // using A2A.AspNetCore once the Assistant module has its first agent (ADR-019).
        return builder;
    }

    /// <summary>Maps the AI protocol endpoint: MCP (Streamable HTTP). Call after UseAuthentication/UseAuthorization.</summary>
    public static IEndpointRouteBuilder MapHrmAi(this IEndpointRouteBuilder app)
    {
        var options = app.ServiceProvider.GetRequiredService<IOptions<AiOptions>>().Value;

        if (options.Enabled && options.Mcp.Enabled)
        {
            app.MapMcp(options.Mcp.Path);
        }

        return app;
    }
}
