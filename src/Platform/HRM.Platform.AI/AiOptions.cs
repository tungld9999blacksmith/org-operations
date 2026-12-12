namespace HRM.Platform.AI;

/// <summary>The "Ai" section in appsettings / environment variables (Ai__ApiKey, Ai__VectorStore__Qdrant__ApiKey go in the secret store).</summary>
public sealed class AiOptions
{
    public const string SectionName = "Ai";

    /// <summary>When disabled, IChatClient is not registered; the UI hides AI commands and every flow can still be done manually (NFR-AI-05).</summary>
    public bool Enabled { get; init; }

    /// <summary>OpenAI-compatible endpoint, for example https://api.openai.com/v1, http://ollama:11434/v1.</summary>
    public string Endpoint { get; init; } = "https://api.openai.com/v1";

    public string ApiKey { get; init; } = "";

    public string ChatModel { get; init; } = "";

    /// <summary>Fallback model used when the primary model fails or times out. Leave empty for no fallback.</summary>
    public string FallbackChatModel { get; init; } = "";

    /// <summary>Maximum time to wait for the primary model before switching to the fallback (ADR-019: timeout with fallback).</summary>
    public TimeSpan ChatTimeout { get; init; } = TimeSpan.FromSeconds(60);

    public string EmbeddingModel { get; init; } = "";

    public VectorStoreOptions VectorStore { get; init; } = new();

    public McpOptions Mcp { get; init; } = new();
}

public enum VectorStoreProvider
{
    /// <summary>Development; runs together with AppHost.</summary>
    Chroma,

    /// <summary>Staging, production.</summary>
    Qdrant,
}

public sealed class VectorStoreOptions
{
    public VectorStoreProvider Provider { get; init; } = VectorStoreProvider.Chroma;

    /// <summary>Vector dimension; must match EmbeddingModel (for example 1536). Qdrant needs it when creating the collection.</summary>
    public int Dimensions { get; init; } = 1536;

    public ChromaOptions Chroma { get; init; } = new();

    public QdrantOptions Qdrant { get; init; } = new();
}

public sealed class ChromaOptions
{
    public string Endpoint { get; init; } = "http://localhost:8000";

    public string Tenant { get; init; } = "default_tenant";

    public string Database { get; init; } = "default_database";
}

public sealed class QdrantOptions
{
    /// <summary>REST endpoint, for example http://qdrant:6333.</summary>
    public string Endpoint { get; init; } = "http://localhost:6333";

    public string ApiKey { get; init; } = "";
}

public sealed class McpOptions
{
    /// <summary>Enabled only when authentication is configured (ADR-016): MCP tools run with the caller's permissions.</summary>
    public bool Enabled { get; init; }

    public string Path { get; init; } = "/mcp";
}
