using System.Net.Http.Json;
using System.Text.Json.Serialization;
using HRM.Platform.Abstractions.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace HRM.Platform.AI.Knowledge;

/// <summary>
/// IKnowledgeIndex adapter over the ChromaDB REST API v2 (dev). Embeddings are created by IEmbeddingGenerator (M.E.AI),
/// Chroma only stores and searches. The collection uses cosine space; score = 1 - distance.
/// </summary>
internal sealed class ChromaKnowledgeIndex(
    HttpClient http,
    IEmbeddingGenerator<string, Embedding<float>> embeddings,
    IOptions<AiOptions> options) : IKnowledgeIndex
{
    private ChromaOptions Chroma => options.Value.VectorStore.Chroma;

    private string Base => $"api/v2/tenants/{Chroma.Tenant}/databases/{Chroma.Database}/collections";

    public async Task UpsertAsync(string collection, IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default)
    {
        if (chunks.Count == 0) return;

        var collectionId = await GetOrCreateCollectionAsync(collection, cancellationToken);
        var vectors = await embeddings.GenerateAsync(chunks.Select(c => c.Text), cancellationToken: cancellationToken);

        var body = new UpsertRequest(
            chunks.Select(c => c.Id).ToList(),
            vectors.Select(v => v.Vector.ToArray()).ToList(),
            chunks.Select(c => c.Text).ToList(),
            chunks.Select(c => c.Metadata).ToList());

        var response = await http.PostAsJsonAsync($"{Base}/{collectionId}/upsert", body, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<KnowledgeHit>> SearchAsync(string collection, string query, int top = 5, CancellationToken cancellationToken = default)
    {
        var collectionId = await GetOrCreateCollectionAsync(collection, cancellationToken);
        var vector = await embeddings.GenerateVectorAsync(query, cancellationToken: cancellationToken);

        var body = new QueryRequest([vector.ToArray()], top, ["documents", "metadatas", "distances"]);
        var response = await http.PostAsJsonAsync($"{Base}/{collectionId}/query", body, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<QueryResponse>(cancellationToken)
                     ?? throw new InvalidOperationException("Chroma returned an empty result.");

        var ids = result.Ids.FirstOrDefault() ?? [];
        return ids.Select((id, i) => new KnowledgeHit(
                id,
                result.Documents?.FirstOrDefault()?.ElementAtOrDefault(i) ?? "",
                1 - (result.Distances?.FirstOrDefault()?.ElementAtOrDefault(i) ?? 1),
                result.Metadatas?.FirstOrDefault()?.ElementAtOrDefault(i) ?? new Dictionary<string, string>()))
            .ToList();
    }

    private async Task<string> GetOrCreateCollectionAsync(string name, CancellationToken cancellationToken)
    {
        var body = new CreateCollectionRequest(name, true, new Dictionary<string, string> { ["hnsw:space"] = "cosine" });
        var response = await http.PostAsJsonAsync(Base, body, cancellationToken);
        response.EnsureSuccessStatusCode();
        var collection = await response.Content.ReadFromJsonAsync<CollectionResponse>(cancellationToken);
        return collection?.Id ?? throw new InvalidOperationException($"Could not create collection {name}.");
    }

    private sealed record CreateCollectionRequest(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("get_or_create")] bool GetOrCreate,
        [property: JsonPropertyName("metadata")] Dictionary<string, string> Metadata);

    private sealed record CollectionResponse([property: JsonPropertyName("id")] string Id);

    private sealed record UpsertRequest(
        [property: JsonPropertyName("ids")] List<string> Ids,
        [property: JsonPropertyName("embeddings")] List<float[]> Embeddings,
        [property: JsonPropertyName("documents")] List<string> Documents,
        [property: JsonPropertyName("metadatas")] List<IReadOnlyDictionary<string, string>> Metadatas);

    private sealed record QueryRequest(
        [property: JsonPropertyName("query_embeddings")] List<float[]> QueryEmbeddings,
        [property: JsonPropertyName("n_results")] int NResults,
        [property: JsonPropertyName("include")] List<string> Include);

    private sealed record QueryResponse(
        [property: JsonPropertyName("ids")] List<List<string>> Ids,
        [property: JsonPropertyName("documents")] List<List<string>>? Documents,
        [property: JsonPropertyName("metadatas")] List<List<Dictionary<string, string>>>? Metadatas,
        [property: JsonPropertyName("distances")] List<List<double>>? Distances);
}
