# Vector store for RAG (Chroma and Qdrant)

HRM puts the vector store behind the port `IKnowledgeIndex` (ADR-019). A module that does RAG depends only on this port, not on Chroma or Qdrant. Relational data (users, cases, processes) stays in PostgreSQL.

> Status: two adapters exist in `Platform/HRM.Platform.AI/Knowledge/`. No module calls `IKnowledgeIndex`yet. No source documents are loaded.

## 1. Port

`Shared/HRM.Platform.Abstractions/AI/IKnowledgeIndex.cs`:

```csharp
public interface IKnowledgeIndex
{
    Task UpsertAsync(string collection, IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KnowledgeHit>> SearchAsync(string collection, string query, int top = 5, CancellationToken cancellationToken = default);
}

public sealed record KnowledgeChunk(string Id, string Text, IReadOnlyDictionary<string, string> Metadata);
public sealed record KnowledgeHit(string Id, string Text, double Score, IReadOnlyDictionary<string, string> Metadata);
```

Key points:

- `Score` is cosine, **higher is closer**. Both adapters convert to the same scale.
- The caller chooses the collection name. The adapter does not create names.
- Metadata keeps the citation source (document name, page, version). This is how answers cite their sources.

## 2. Two adapters

| | Chroma | Qdrant |
|---|---|---|
| When | Dev, running with AppHost | Staging, production |
| Class | `ChromaKnowledgeIndex` | `QdrantKnowledgeIndex` |
| Registration | `Ai:VectorStore:Provider = Chroma` (default) | `Provider = Qdrant` |
| Endpoint | `Ai:VectorStore:Chroma:Endpoint` (default `http://localhost:8000`) | `Ai:VectorStore:Qdrant:Endpoint` (default `http://localhost:6333`) |
| Authentication | none | `api-key` header from `Ai:VectorStore:Qdrant:ApiKey` |
| Image | `chromadb/chroma:1.5.9` (AppHost) | `qdrant/qdrant:v1.19.0` (compose infra) |

The adapter is chosen at startup: `AiHostingExtensions` registers `IKnowledgeIndex` based on `Provider`. Changing the provider does not move the data; documents must be loaded again.

Qdrant configuration for the infra compose:

```yaml
# docker-compose.infra.yml
qdrant:
  image: qdrant/qdrant:v1.19.0
  environment:
    QDRANT__SERVICE__API_KEY: ${QDRANT_API_KEY:-hrm_dev_qdrant_key}
  ports:
    - "127.0.0.1:6333:6333"
```

The API in a container calls `http://qdrant:6333`; the API run with dotnet calls `http://localhost:6333` (profile `http-infra` already sets `Ai__VectorStore__Qdrant__Endpoint`).

## 3. Dimensions and model

`Ai:VectorStore:Dimensions` (default `1536`) must match the embedding model in use. Qdrant needs the number of dimensions when a collection is created; if they do not match, the upsert fails. Changing the embedding model means **reloading the whole** collection; two models cannot be mixed in one collection.

## 4. Content rules

- Only **approved internal** documents go into the index: policies, procedures, reviewed FAQs.
- Do not put personal data (full names, Citizen IDs, emails, employee records) in chunks or metadata. The description in `IKnowledgeIndex` states this.
- Check the copyright and effective date of a document before loading it. Record the version in the metadata.
- A question that contains user data must go through the masker ([security-pii.md](security-pii.md)) before it is sent.

## 5. Check

Qdrant has a REST API:

```powershell
curl http://localhost:6333/readyz                                 # 200
curl http://localhost:6333/collections -H "api-key: hrm_dev_qdrant_key"
```

Chroma (AppHost):

```powershell
curl http://localhost:8000/api/v2/heartbeat
```

Port contract: there are no integration tests for the adapters. When you write them, use `HRM.IntegrationTests` with a real container (Testcontainers, not added to the project yet). See [testing.md](testing.md).

## 6. When the configuration changes

- Changing `Provider` or the endpoint requires an API restart.
- Renaming a collection does not delete the old one. Clean it up by hand after checking.
- Do not commit a real `QDRANT_API_KEY` value. The values in compose are for development machines only ([security-pii.md](security-pii.md) section 6).

## References

- [Qdrant: query points](https://api.qdrant.tech/api-reference/search/query-points) and [payload indexes](https://qdrant.tech/documentation/manage-data/indexing/).
- [ai-platform.md](ai-platform.md): general AI configuration.
