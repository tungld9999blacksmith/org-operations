using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using HRM.Platform.Abstractions.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace HRM.Platform.AI.Knowledge;

/// <summary>
/// IKnowledgeIndex adapter over the Qdrant REST API (staging, production). Cosine collection, created if it does not exist.
/// Qdrant accepts only numeric ids or UUIDs, so string ids are hashed into a stable UUID; the original id is stored in the "_id" payload.
/// </summary>
internal sealed class QdrantKnowledgeIndex(
    HttpClient http,
    IEmbeddingGenerator<string, Embedding<float>> embeddings,
    IOptions<AiOptions> options) : IKnowledgeIndex
{
    private const string TextKey = "_text";
    private const string IdKey = "_id";

    public async Task UpsertAsync(string collection, IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default)
    {
        if (chunks.Count == 0) return;

        await EnsureCollectionAsync(collection, cancellationToken);
        var vectors = await embeddings.GenerateAsync(chunks.Select(c => c.Text), cancellationToken: cancellationToken);

        var points = chunks.Select((c, i) =>
        {
            var payload = new Dictionary<string, string>(c.Metadata) { [TextKey] = c.Text, [IdKey] = c.Id };
            return new Point(ToUuid(c.Id), vectors[i].Vector.ToArray(), payload);
        }).ToList();

        var response = await http.PutAsJsonAsync($"collections/{collection}/points?wait=true", new UpsertRequest(points), cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<KnowledgeHit>> SearchAsync(string collection, string query, int top = 5, CancellationToken cancellationToken = default)
    {
        await EnsureCollectionAsync(collection, cancellationToken);
        var vector = await embeddings.GenerateVectorAsync(query, cancellationToken: cancellationToken);

        var response = await http.PostAsJsonAsync(
            $"collections/{collection}/points/search", new SearchRequest(vector.ToArray(), top, true), cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SearchResponse>(cancellationToken)
                     ?? throw new InvalidOperationException("Qdrant returned an empty result.");

        return result.Result.Select(p =>
        {
            var payload = p.Payload ?? new Dictionary<string, string>();
            var metadata = payload.Where(kv => kv.Key is not (TextKey or IdKey)).ToDictionary(kv => kv.Key, kv => kv.Value);
            return new KnowledgeHit(payload.GetValueOrDefault(IdKey, p.Id), payload.GetValueOrDefault(TextKey, ""), p.Score, metadata);
        }).ToList();
    }

    private async Task EnsureCollectionAsync(string collection, CancellationToken cancellationToken)
    {
        var exists = await http.GetFromJsonAsync<ExistsResponse>($"collections/{collection}/exists", cancellationToken);
        if (exists?.Result.Exists == true) return;

        var body = new CreateCollectionRequest(new VectorParams(options.Value.VectorStore.Dimensions, "Cosine"));
        var response = await http.PutAsJsonAsync($"collections/{collection}", body, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static string ToUuid(string id) => new Guid(MD5.HashData(Encoding.UTF8.GetBytes(id))).ToString();

    private sealed record Point(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("vector")] float[] Vector,
        [property: JsonPropertyName("payload")] Dictionary<string, string> Payload);

    private sealed record UpsertRequest([property: JsonPropertyName("points")] List<Point> Points);

    private sealed record SearchRequest(
        [property: JsonPropertyName("vector")] float[] Vector,
        [property: JsonPropertyName("limit")] int Limit,
        [property: JsonPropertyName("with_payload")] bool WithPayload);

    private sealed record SearchResponse([property: JsonPropertyName("result")] List<ScoredPoint> Result);

    private sealed record ScoredPoint(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("score")] double Score,
        [property: JsonPropertyName("payload")] Dictionary<string, string>? Payload);

    private sealed record ExistsResponse([property: JsonPropertyName("result")] ExistsResult Result);

    private sealed record ExistsResult([property: JsonPropertyName("exists")] bool Exists);

    private sealed record CreateCollectionRequest([property: JsonPropertyName("vectors")] VectorParams Vectors);

    private sealed record VectorParams(
        [property: JsonPropertyName("size")] int Size,
        [property: JsonPropertyName("distance")] string Distance);
}
