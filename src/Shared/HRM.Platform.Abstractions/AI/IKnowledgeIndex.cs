namespace HRM.Platform.Abstractions.AI;

/// <summary>
/// Chỉ mục tri thức cho RAG (chính sách, quy trình, FAQ). Adapter: ChromaDB (dev) hoặc Qdrant (staging, production),
/// chọn bằng cấu hình Ai:VectorStore:Provider (ADR-019). Chỉ lưu tài liệu nội bộ đã duyệt, không lưu dữ liệu cá nhân.
/// </summary>
public interface IKnowledgeIndex
{
    Task UpsertAsync(string collection, IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeHit>> SearchAsync(string collection, string query, int top = 5, CancellationToken cancellationToken = default);
}

public sealed record KnowledgeChunk(string Id, string Text, IReadOnlyDictionary<string, string> Metadata);

/// <param name="Score">Độ tương đồng cosine, càng cao càng gần (đã quy đổi giống nhau giữa các adapter).</param>
public sealed record KnowledgeHit(string Id, string Text, double Score, IReadOnlyDictionary<string, string> Metadata);
