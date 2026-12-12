# Vector store cho RAG (Chroma và Qdrant)

HRM đưa vector store vào sau cổng `IKnowledgeIndex` (ADR-019). Module nào làm RAG chỉ phụ thuộc vào cổng này, không phụ thuộc Chroma hay Qdrant. Dữ liệu quan hệ (người dùng, hồ sơ, process) vẫn ở PostgreSQL.

> Trạng thái: hai adapter đã có trong `Platform/HRM.Platform.AI/Knowledge/`. Chưa có module nào gọi `IKnowledgeIndex`. Chưa có tài liệu nguồn nào được nạp.

## 1. Cổng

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

- `Score` là cosine, **cao hơn là gần hơn**. Hai adapter quy đổi về cùng một thang.
- Tên collection do người gọi chọn. Adapter không tự tạo tên.
- Metadata giữ nguồn trích dẫn (tên tài liệu, trang, phiên bản). Đây là cách trả lời có dẫn nguồn.

## 2. Hai adapter

| | Chroma | Qdrant |
|---|---|---|
| Khi nào | Dev, chạy cùng AppHost | Staging, production |
| Lớp | `ChromaKnowledgeIndex` | `QdrantKnowledgeIndex` |
| Registration | `Ai:VectorStore:Provider = Chroma` (default) | `Provider = Qdrant` |
| Endpoint | `Ai:VectorStore:Chroma:Endpoint` (mặc định `http://localhost:8000`) | `Ai:VectorStore:Qdrant:Endpoint` (mặc định `http://localhost:6333`) |
| Authentication | none | `api-key` header from `Ai:VectorStore:Qdrant:ApiKey` |
| Image | `chromadb/chroma:1.5.9` (AppHost) | `qdrant/qdrant:v1.19.0` (compose infra) |

Chọn adapter khi khởi động: `AiHostingExtensions` đăng ký `IKnowledgeIndex` theo `Provider`. Đổi provider không tự chuyển dữ liệu; phải nạp lại tài liệu.

Cấu hình Qdrant theo compose infra:

```yaml
# docker-compose.infra.yml
qdrant:
  image: qdrant/qdrant:v1.19.0
  environment:
    QDRANT__SERVICE__API_KEY: ${QDRANT_API_KEY:-hrm_dev_qdrant_key}
  ports:
    - "127.0.0.1:6333:6333"
```

API trong container gọi `http://qdrant:6333`; API chạy bằng dotnet gọi `http://localhost:6333` (profile `http-infra` đã đặt `Ai__VectorStore__Qdrant__Endpoint`).

## 3. Số chiều và model

`Ai:VectorStore:Dimensions` (mặc định `1536`) phải khớp model embedding đang dùng. Qdrant cần số chiều khi tạo collection; nếu không khớp, upsert lỗi. Đổi model embedding nghĩa là **nạp lại toàn bộ** collection, không thể trộn hai model trong một collection.

## 4. Quy tắc nội dung

- Chỉ đưa tài liệu **nội bộ đã được duyệt** vào index: chính sách, quy trình, FAQ đã kiểm.
- Không đưa dữ liệu cá nhân (họ tên, CCCD, email, hồ sơ người lao động) vào chunk hay metadata. Mô tả trong `IKnowledgeIndex` đã nêu điều này.
- Kiểm tra bản quyền và ngày hiệu lực của tài liệu trước khi nạp. Ghi phiên bản vào metadata.
- Câu hỏi gửi đi phải qua masker ([security-pii.md](security-pii.md)) nếu chứa dữ liệu người dùng.

## 5. Kiểm tra

Qdrant có API REST:

```powershell
curl http://localhost:6333/readyz                                 # 200
curl http://localhost:6333/collections -H "api-key: hrm_dev_qdrant_key"
```

Chroma (AppHost):

```powershell
curl http://localhost:8000/api/v2/heartbeat
```

Port contract: không có test tích hợp cho adapter. Khi viết, dùng `HRM.IntegrationTests` với container thật (Testcontainers, chưa thêm vào project). Xem [testing.md](testing.md).

## 6. Khi đổi cấu hình

- Đổi `Provider` hoặc endpoint cần khởi động lại API.
- Đổi tên collection không xoá collection cũ. Dọn bằng tay sau khi kiểm tra.
- Không commit `QDRANT_API_KEY` thật. Giá trị trong compose chỉ dành cho máy phát triển ([security-pii.md](security-pii.md) mục 6).

## References

- [Qdrant: query points](https://api.qdrant.tech/api-reference/search/query-points) và [payload indexes](https://qdrant.tech/documentation/manage-data/indexing/).
- [ai-platform.md](ai-platform.md): cấu hình AI chung.
