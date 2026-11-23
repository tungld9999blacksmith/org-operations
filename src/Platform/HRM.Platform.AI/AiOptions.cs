namespace HRM.Platform.AI;

/// <summary>Cấu hình mục "Ai" trong appsettings / biến môi trường (Ai__ApiKey, Ai__VectorStore__Qdrant__ApiKey ở secret store).</summary>
public sealed class AiOptions
{
    public const string SectionName = "Ai";

    /// <summary>Tắt thì không đăng ký IChatClient; UI ẩn lệnh AI, mọi luồng vẫn làm tay được (NFR-AI-05).</summary>
    public bool Enabled { get; init; }

    /// <summary>Endpoint tương thích OpenAI, ví dụ https://api.openai.com/v1, http://ollama:11434/v1.</summary>
    public string Endpoint { get; init; } = "https://api.openai.com/v1";

    public string ApiKey { get; init; } = "";

    public string ChatModel { get; init; } = "";

    /// <summary>Model dự phòng khi model chính lỗi hoặc quá thời gian. Để trống thì không có dự phòng.</summary>
    public string FallbackChatModel { get; init; } = "";

    /// <summary>Thời gian tối đa chờ model chính trước khi chuyển sang dự phòng (ADR-019: timeout có fallback).</summary>
    public TimeSpan ChatTimeout { get; init; } = TimeSpan.FromSeconds(60);

    public string EmbeddingModel { get; init; } = "";

    public VectorStoreOptions VectorStore { get; init; } = new();

    public McpOptions Mcp { get; init; } = new();
}

public enum VectorStoreProvider
{
    /// <summary>Dev, chạy cùng AppHost.</summary>
    Chroma,

    /// <summary>Staging, production.</summary>
    Qdrant,
}

public sealed class VectorStoreOptions
{
    public VectorStoreProvider Provider { get; init; } = VectorStoreProvider.Chroma;

    /// <summary>Số chiều vector, phải khớp EmbeddingModel (ví dụ 1536). Qdrant cần khi tạo collection.</summary>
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
    /// <summary>REST endpoint, ví dụ http://qdrant:6333.</summary>
    public string Endpoint { get; init; } = "http://localhost:6333";

    public string ApiKey { get; init; } = "";
}

public sealed class McpOptions
{
    /// <summary>Chỉ bật khi đã cấu hình xác thực (ADR-016): công cụ MCP chạy với quyền người gọi.</summary>
    public bool Enabled { get; init; }

    public string Path { get; init; } = "/mcp";
}
