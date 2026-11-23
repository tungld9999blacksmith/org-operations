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
    /// Đăng ký hạ tầng AI. Gọi sau AddPlatform() (cần IDistributedCache Redis cho cache phản hồi model).
    /// Telemetry AI (span GenAI của M.E.AI, Semantic Kernel, MCP) đi qua OpenTelemetry; collector chuyển thêm sang Langfuse.
    /// <paramref name="toolAssemblies"/>: assembly module chứa công cụ MCP ([McpServerToolType]).
    /// </summary>
    public static IHostApplicationBuilder AddHrmAi(this IHostApplicationBuilder builder, params Assembly[] toolAssemblies)
    {
        var section = builder.Configuration.GetSection(AiOptions.SectionName);
        builder.Services.Configure<AiOptions>(section);
        var options = section.Get<AiOptions>() ?? new AiOptions();

        builder.Services.AddSingleton<IDataMasker, RegexDataMasker>();

        if (!options.Enabled)
        {
            return builder;
        }

        var clientOptions = new OpenAIClientOptions { Endpoint = new Uri(options.Endpoint) };
        var credential = new ApiKeyCredential(options.ApiKey);

        // IChatClient: che dữ liệu → cache Redis → gọi tool → OpenTelemetry (GenAI) → log → model.
        // Model chính, có dự phòng và timeout nếu cấu hình Ai:FallbackChatModel (ADR-019).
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

        // Semantic Kernel dùng IChatClient đã đăng ký; plugin do module Assistant thêm.
        builder.Services.AddKernel();

        // Vector store cho RAG: Chroma (dev) hoặc Qdrant (staging, production), cùng port IKnowledgeIndex.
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

        // MCP server: công cụ trong slice của module (file <UseCase>Tool.cs) gọi lại handler qua ISender.
        if (options.Mcp.Enabled)
        {
            var mcp = builder.Services.AddMcpServer().WithHttpTransport();
            foreach (var assembly in toolAssemblies)
            {
                mcp.WithToolsFromAssembly(assembly);
            }
        }

        // A2A (Agent2Agent): công bố Agent Card (/.well-known/agent-card.json) và task endpoint cho agent HRM
        // bằng A2A.AspNetCore khi module Assistant có agent đầu tiên (ADR-019).
        return builder;
    }

    /// <summary>Map endpoint giao thức AI: MCP (Streamable HTTP). Gọi sau UseAuthentication/UseAuthorization.</summary>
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
