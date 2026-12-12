namespace HRM.Platform.Abstractions.AI;

/// <summary>
/// Knowledge index for RAG (policies, procedures, FAQ). Adapters: ChromaDB (dev) or Qdrant (staging, production),
/// selected by the Ai:VectorStore:Provider setting (ADR-019). Stores only approved internal documents, never personal data.
/// </summary>
public interface IKnowledgeIndex
{
    Task UpsertAsync(string collection, IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeHit>> SearchAsync(string collection, string query, int top = 5, CancellationToken cancellationToken = default);
}

public sealed record KnowledgeChunk(string Id, string Text, IReadOnlyDictionary<string, string> Metadata);

/// <param name="Score">Cosine similarity; higher means closer (normalized the same way across adapters).</param>
public sealed record KnowledgeHit(string Id, string Text, double Score, IReadOnlyDictionary<string, string> Metadata);
