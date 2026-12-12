# api_sync — Đồng bộ API giữa backend (.NET) và frontend (React)

Tool dòng lệnh (Python, chỉ dùng thư viện chuẩn) đọc **OpenAPI** do backend ASP.NET Core
sinh ra rồi:

1. **Sinh TypeScript** (`interface` / `type`) cho các model request/response, để `hrm-web` dùng.
2. **Liệt kê** model, endpoint và các trường của từng model.
3. **Lưu version theo ngày giờ** mỗi lần sync, kèm **lịch sử** và **snapshot** schema.
4. **Kiểm tra thay đổi**: model/endpoint nào đổi input hay output so với lần sync trước, rồi **sync lại**.
5. **Sinh dữ liệu mẫu JSON** (`mock`) theo schema, với số lượng tuỳ ý. Các trường văn bản dài có thể
   nhờ **LLM** viết nội dung có nghĩa (`hints` + `mock --llm`).

Tool là bản port từ `ev-care/P-146/tools/api_sync` (FastAPI) sang HRM (.NET 10). Khác biệt chính:

| | `ev-care` (FastAPI) | `hrm` (.NET) |
|---|---|---|
| Nguồn schema | `http://localhost:8000/openapi.json` | `http://localhost:5145/openapi/v1.json` |
| Requirement | Running the backend is enough | Backend runs in **Development** (`MapOpenApi()` is enabled only in this environment) |
| Output (response) | Mọi response trừ 422 | Chỉ response **2xx**; lỗi 4xx/5xx là `ProblemDetails` dùng chung nên bị bỏ qua |
| Model name | Split by module at `__` | Use the short class name; if it clashes, use the full name with its namespace |
| Frontend đích | `frontend/src/shared/api/generated` | `src/hrm-web/src/shared/api/generated` |
| Dữ liệu mẫu | `frontend/src/mocks/generated` | `src/hrm-web/src/shared/api/generated/mocks` |
| Ngữ cảnh cho LLM | Nghiệp vụ EV | Nghiệp vụ HR (onboarding, offboarding, nghỉ phép, OT, chấm công...) |

```
tools/api_sync/
  .env.example   mẫu cấu hình (copy thành .env, không commit)
  api_sync.py    CLI: config, list, check, sync, history, mock, hints
  openapi.py     đọc OpenAPI, phân loại model input/output, chọn model
  typescript.py  sinh TypeScript
  diff.py        so sánh 2 phiên bản schema
  store.py       version, lịch sử, snapshot
  mockdata.py    sinh dữ liệu mẫu JSON
  hints.py       sinh file hints cho LLM
  llm.py         gọi LLM (HTTP thuần, không cần SDK)
  settings.py    đọc cấu hình từ .env
  api_hints.json ý nghĩa các trường văn bản dài (sinh bằng `hints`, nên commit)
```

---

## 1. Cách hoạt động

ASP.NET Core (Microsoft.AspNetCore.OpenApi) biến các DTO và endpoint thành OpenAPI 3.1. Tool đọc
`components.schemas` và `paths`, rồi:

- Model dùng trong **request body** → `input`; dùng trong **response 2xx** → `output` (có thể là `both`).
  Model con được tính theo (vd. `AddressDto` nằm trong `TemplateDto`).
- Hỗ trợ cả OpenAPI 3.0 (`nullable: true`) và 3.1 (`type: ["string", "null"]`, `anyOf` với `null`).

> **Vì sao không parse code C# hay TypeScript?** OpenAPI đã là cấu trúc chuẩn, đầy đủ kiểu, bắt buộc,
> enum, `maxLength`, mô tả... Không cần Roslyn hay ts-morph.

---

## 2. Bắt đầu nhanh

Yêu cầu: Python **3.11+** (đã kiểm thử với 3.12). Không cần cài thư viện nào thêm.

### Bước 1 — Khởi động backend

Mở một terminal riêng, chạy từ thư mục `hrm/src`:

```powershell
cd src
dotnet run --project Host/HRM.Api --launch-profile http
```

Chờ thấy `Now listening on: http://localhost:5145`, rồi để terminal đó chạy. Profile `http` đặt
`ASPNETCORE_ENVIRONMENT=Development`, nên OpenAPI được bật.

> ⚠️ Ở môi trường khác Development, `/openapi/v1.json` trả 404 và tool báo lỗi `HTTP 404`.

### Bước 2 — Kiểm tra cấu hình và kết nối

Từ thư mục `hrm/`:

```powershell
python tools/api_sync/api_sync.py config
```

Kết quả khi backend chạy:

```
Env file:      .../hrm/tools/api_sync/.env (not created (defaults in use))
Source:        http://localhost:5145/openapi/v1.json
Sync out:      .../hrm/src/hrm-web/src/shared/api/generated

Backend:       UP - 58 model(s), 20 endpoint(s)
```

Lệnh trả exit code `1` khi backend không chạy.

### Bước 3 — Cấu hình tuỳ chọn

Không bắt buộc: mặc định đã đúng. Muốn đổi cổng hoặc thư mục đích thì copy file mẫu:

```powershell
Copy-Item tools/api_sync/.env.example tools/api_sync/.env
```

| Variable | Default | Meaning |
|---|---|---|
| `API_SYNC_SOURCE` | `http://localhost:5145/openapi/v1.json` | OpenAPI JSON URL, or a `.json` file path |
| `API_SYNC_OUT` | `src/hrm-web/src/shared/api/generated` | Folder where the TypeScript file and `.api-sync/` are written |
| `API_SYNC_MOCK_OUT` | `src/hrm-web/src/shared/api/generated/mocks` | Folder where sample JSON data is written (`mock` command) |
| `API_SYNC_HINTS_FILE` | `tools/api_sync/api_hints.json` | Hints file (written by `hints`, read automatically by `mock`) |
| `LLM_PROVIDER` | `openai` | `openai` \| `anthropic` \| `gemini` \| `grok` \| `deepseek` |
| `LLM_API_KEY` | — | API key of the provider above (only needed for `--llm`) |
| `LLM_MODEL` | per provider | Model name; leave empty for the default |
| `LLM_BASE_URL` | per provider | Optional: OpenAI-compatible server (Ollama, LM Studio, internal proxy) |

- Đường dẫn tương đối tính từ **thư mục gốc `hrm/`**, chạy tool ở đâu cũng cho cùng kết quả.
- **Thứ tự ưu tiên:** tham số dòng lệnh (`--source`, `--out`) > biến môi trường của shell > `.env` > mặc định.
- `.env` đã nằm trong `.gitignore` của repo. **Không commit API key.** Tool không đọc `src/Host/**/appsettings*.json`.

---

## 3. Các lệnh

Chạy từ thư mục `hrm/`. Mọi lệnh đều nhận `--source` và `--out`:

| Option | Meaning |
|---|---|
| `--source` | `http(s)://...` URL or `.json` file (see the table below) |
| `--out` | Folder for the TypeScript file and sync state |

| `--source` | Khi nào dùng |
|---|---|
| `http://localhost:5145/openapi/v1.json` (default) | Backend running: **the standard way** |
| `.json` file path | Saved snapshot, or an OpenAPI file exported from CI or another machine. YAML is not supported |

### 3.1 `list` — liệt kê model, endpoint, trường

```powershell
# Tất cả model: tên TS, loại (input/output/both/unused), số trường, số endpoint, đã sync chưa
python tools/api_sync/api_sync.py list

# Chỉ model input / output
python tools/api_sync/api_sync.py list --kind input

# Chỉ model dùng bởi endpoint có tag
python tools/api_sync/api_sync.py list --tag Onboarding

# Endpoint kèm model input / output
python tools/api_sync/api_sync.py list --endpoints --tag Onboarding

# Các trường của 1 model
python tools/api_sync/api_sync.py list --fields TemplateDto
```

### 3.2 `sync` — sinh TypeScript và lưu version

```powershell
# Lần đầu: tất cả model
python tools/api_sync/api_sync.py sync --all

# Chọn model cụ thể (tên hoặc glob); model phụ thuộc được thêm tự động để file luôn compile
python tools/api_sync/api_sync.py sync --models TemplateDto "*Request"

# Theo tag endpoint và/hoặc chỉ input/output
python tools/api_sync/api_sync.py sync --tag Onboarding --kind output

# Dùng `type` thay vì `interface`, đổi tên file
python tools/api_sync/api_sync.py sync --style type --file onboarding-types.ts

# Xem trước, không ghi gì
python tools/api_sync/api_sync.py sync --dry-run          # chỉ in số model
python tools/api_sync/api_sync.py sync --dry-run --print  # in cả nội dung TypeScript
```

| Option | Meaning |
|---|---|
| `--models A B` / `--models "A,B"` | Model names or globs (`*Dto`), case-insensitive |
| `--tag T1 T2` | Only models used by endpoints with the tag |
| `--kind input\|output\|all` | Only input or output models |
| `--all` | Ignores the saved selection and syncs everything |
| `--style interface\|type` | Declaration style (default `interface`) |
| `--file NAME` | File name inside `--out` (default `api-models.ts`) |
| `--force` | Regenerates even without changes |
| `--dry-run`, `--print` | Does not write files / prints the content |

**Lựa chọn được nhớ:** lần sau chỉ cần `sync`, tool dùng lại đúng lựa chọn cũ. Nếu schema không đổi,
tool báo `Up to date` và không tạo version mới.

File sinh ra (rút gọn):

```ts
/* eslint-disable */
// AUTO-GENERATED by tools/api_sync — do not edit by hand; run `api_sync.py sync`.
// Sync version: 2026-11-23_100612
// Synced at:    2026-11-23T10:06:12+07:00
// Source:       http://localhost:5145/openapi/v1.json
// API:          HRM.Api 1.0.0

/** Used by: POST /api/v1/onboarding/templates (input) */
export interface TemplateWriteRequest {
  name: string;
  /** @format int64 */
  departmentId?: number;
  status?: TemplateStatus;
}

export type TemplateStatus = "Draft" | "Published" | "Retired";
```

Quy tắc chuyển kiểu:

| OpenAPI / .NET | TypeScript |
|---|---|
| `string`, `date`, `date-time`, `uuid` | `string` (JSDoc ghi `@format`) |
| `integer`, `number` | `number` |
| `nullable` / `type: ["x","null"]` / `anyOf` có `null` | `X \| null` |
| Trường không bắt buộc | `field?:` |
| `enum` in C# (`JsonStringEnumConverter`) | string union: `"a" \| "b"` |
| `array` | `X[]` |
| `Dictionary<string, X>` | `Record<string, X>` |
| `description` trong schema | JSDoc `/** ... */` |

> Để chuỗi enum xuất hiện đúng, backend cần đăng ký `JsonStringEnumConverter`. Nếu không, enum là số.

### 3.3 `check` — xem schema nào thay đổi

So sánh schema hiện tại với lần sync gần nhất (hoặc một version cụ thể). Chỉ tính thay đổi cấu trúc
(kiểu, bắt buộc, enum, thêm/xoá trường, tham số); sửa mô tả không tính.

```powershell
python tools/api_sync/api_sync.py check
python tools/api_sync/api_sync.py check --against 2026-11-23_100612
```

Ví dụ kết quả (lấy từ một lần thử với contract onboarding):

```
Models:
  [changed] PageMeta *
      ~ totalPages: number  ->  string
  [changed] Template *
      - stepCount?: number
Endpoints:
  [changed] GET /onboarding/templates
      output schema changed via PageMeta, Template
  [changed] POST /onboarding/templates
      output schema changed via Template
(* = model included in the last synced TypeScript file)
```

- `+` trường mới, `-` trường bị xoá, `~` đổi kiểu hoặc đổi bắt buộc.
- Mỗi endpoint cho biết thay đổi nằm ở **input** hay **output**, và do model nào.
- Exit code: `0` = không đổi, `1` = có thay đổi.

Sau khi xem, chạy `sync` để sinh lại; phần thay đổi được in ra và ghi vào lịch sử.

### 3.4 `history` — lịch sử sync

```powershell
python tools/api_sync/api_sync.py history
python tools/api_sync/api_sync.py history --limit 5
```

### 3.5 `mock` — sinh dữ liệu mẫu JSON

```powershell
# 20 bản ghi cho mỗi model -> <API_SYNC_MOCK_OUT>/<Model>.json
python tools/api_sync/api_sync.py mock TemplateDto ProcessUpdate -n 20

# In ra màn hình, cố định seed để lần nào cũng ra cùng dữ liệu
python tools/api_sync/api_sync.py mock TemplateWriteRequest -n 3 --seed 42 --stdout

# Trường văn bản dài do LLM viết, tiếng Việt
python tools/api_sync/api_sync.py mock ProcessUpdate -n 10 --llm --lang vi
```

| Option | Meaning |
|---|---|
| `-n, --count` | Number of records per model (default 5) |
| `--mock-out DIR` | Output folder (default `API_SYNC_MOCK_OUT`) |
| `--stdout` | In JSON thay vì ghi file |
| `--seed N` | Reproducible data |
| `--set FIELD=VALUE` | Forces a value for a field (repeatable, see below) |
| `--locale` | Faker locale if installed (default `vi_VN`) |
| `--llm` | Uses an LLM to write long text fields |
| `--llm-provider`, `--llm-model` | Changes the provider / model for this run |
| `--llm-fields f1 Model.f2` | Specifies additional fields for the LLM to write |
| `--no-auto-long-text` | Turns off auto-detection; use only `--llm-fields` |
| `--hints FILE` | Hints file (default `API_SYNC_HINTS_FILE` if it exists) |
| `--lang vi\|en\|...` | Language the LLM writes in (default `vi`) |

**Cách chọn giá trị cho mỗi trường** (theo thứ tự ưu tiên):

1. `--set` của người dùng.
2. `const`, `enum`, `examples` trong schema; `default` (với chuỗi).
3. `format`: `date`, `date-time`, `email`, `uuid`, `uri`...
4. Theo tên trường: email, số điện thoại VN (`09xxxxxxxx`), CCCD 12 số, MST 10 số, họ tên, địa chỉ,
   phường/quận/tỉnh, ngày sinh (18–60 tuổi), giờ `HH:mm`, mã/ID...
5. Theo kiểu, luôn nằm trong `minLength/maxLength`, `minimum/maximum`, `pattern` số.

Các khoảng số mặc định (lương, giờ OT, số ngày...) chỉ để dữ liệu trông thực tế khi test. Đó **không phải
quy tắc nghiệp vụ**.

**`--set` cho quy tắc mà schema không thể hiện** (validate ở tầng service): giá trị là JSON nếu parse được
(số, `true`, mảng, object), ngược lại là chuỗi. Khoá có thể là `field` hoặc `Model.field`.

```powershell
python tools/api_sync/api_sync.py mock TemplateWriteRequest -n 10 --set TemplateWriteRequest.name=Onboarding-Sales --set score=5
```

#### Văn bản dài bằng LLM

Trường được coi là **văn bản dài** khi là chuỗi tự do (không enum/format) và:
- `maxLength >= 200`, **hoặc**
- không có `maxLength` và tên chứa: `description, content, note, comment, message, summary,
  terms, detail, bio, body, instruction, feedback, review, remark`;
- trừ các trường đã có quy tắc riêng (địa chỉ, tên, ID, email...);
- cộng thêm các trường khai báo trong `--llm-fields`.

To make the LLM write **meaningful** output, each field is sent with its meaning (file hints → `description` of
schema → tên trường), mục đích model, endpoint dùng model, và các trường cùng bản ghi. Gửi theo lô
25 trường mỗi lần gọi. Nếu LLM lỗi, tool **không dừng**: giữ câu placeholder và in cảnh báo.

Cấu hình LLM nằm trong `tools/api_sync/.env` (không dùng chung với backend):

| `LLM_PROVIDER` | Default model | Default base URL |
|---|---|---|
| `openai` (default) | `gpt-4o-mini` | `https://api.openai.com/v1` |
| `anthropic` | `claude-haiku-4-5-20251001` | `https://api.anthropic.com/v1` |
| `gemini` | `gemini-2.5-flash` | `https://generativelanguage.googleapis.com/v1beta/openai` |
| `grok` | `grok-4` | `https://api.x.ai/v1` |
| `deepseek` | `deepseek-chat` | `https://api.deepseek.com` |

Thiếu `LLM_API_KEY` thì `mock --llm` dừng với lỗi rõ ràng; `mock` không có `--llm` vẫn chạy bình thường.

### 3.6 `hints` — sinh file `api_hints.json`

Tạo sẵn file hints cho `mock --llm`: mỗi model có trường văn bản dài được một khoá `Model` (mục đích
model) và mỗi trường một khoá `Model.field` (ý nghĩa trường).

```powershell
# Tất cả model có trường văn bản dài -> API_SYNC_HINTS_FILE
python tools/api_sync/api_sync.py hints

# Cho LLM viết bản nháp, bằng tiếng Việt
python tools/api_sync/api_sync.py hints --llm --lang vi

# Xem trước / viết lại từ đầu
python tools/api_sync/api_sync.py hints --stdout
python tools/api_sync/api_sync.py hints --force
```

- **Không ghi đè phần đã sửa:** chạy lại `hints` chỉ **thêm** khoá mới (vd. sau khi backend có DTO mới);
  giá trị đã có giữ nguyên. `--force` mới viết lại toàn bộ bản nháp.
- Giá trị ban đầu lấy theo thứ tự: `description` trong OpenAPI (nếu backend có xuất), bản nháp của LLM
  (`--llm`), rồi câu mẫu theo tên trường.
- Nên sửa lại file cho đúng nghiệp vụ rồi commit. Mô tả lâu dài nên nằm ngay trong schema của backend
  (để đi vào OpenAPI, JSDoc và prompt LLM). Cách đưa mô tả vào OpenAPI của .NET 10 cần kiểm tra trong
  cấu hình `AddOpenApi` của backend; hiện `Program.cs` chưa có cấu hình đó.

---

## 4. Version, lịch sử, snapshot

Trạng thái lưu cạnh file TypeScript, trong `src/hrm-web/src/shared/api/generated/.api-sync/`.
**Nên commit** để cả team dùng chung mốc so sánh:

```
src/hrm-web/src/shared/api/generated/
  api-models.ts
  .api-sync/
    manifest.json               lần sync gần nhất: version, ngày giờ, nguồn, lựa chọn, danh sách model
    history.jsonl               mỗi dòng một lần sync (chỉ ghi thêm)
    snapshots/<version>.json    toàn bộ OpenAPI tại lần sync đó
```

- **Version** = ngày giờ sync, dạng `YYYY-MM-DD_HHMMSS`, cũng ghi ở đầu file TS.
- **Khôi phục phiên bản cũ**: dùng snapshot làm nguồn:

  ```powershell
  python tools/api_sync/api_sync.py sync --force --source src/hrm-web/src/shared/api/generated/.api-sync/snapshots/2026-11-23_100612.json
  ```

---

## 5. Quy trình gợi ý

```powershell
# 0. Terminal riêng: bật backend (Development) và để nó chạy
cd src; dotnet run --project Host/HRM.Api --launch-profile http

# 1. Kiểm tra cấu hình và backend
python tools/api_sync/api_sync.py config

# 2. Sau khi backend đổi DTO hoặc endpoint
python tools/api_sync/api_sync.py check      # xem input/output nào đổi
python tools/api_sync/api_sync.py sync       # sinh lại TS, lưu version mới
python tools/api_sync/api_sync.py history --limit 3

# 3. Dữ liệu mẫu cho màn hình (lần đầu hoặc khi có DTO mới)
python tools/api_sync/api_sync.py hints            # sửa lại file hints cho đúng nghiệp vụ, rồi commit
python tools/api_sync/api_sync.py list --endpoints --tag Onboarding
python tools/api_sync/api_sync.py mock ProcessUpdate -n 30 --llm

# 4. Kiểm tra kiểu phía frontend
cd src/hrm-web; npx tsc -b
```

CI hoặc pre-commit: `python tools/api_sync/api_sync.py check` trả exit `1` khi TypeScript chưa được
sync theo backend (cần backend đang chạy, hoặc truyền `--source` là file JSON đã commit).

---

## 6. Việc cần lưu ý khi dùng với frontend

- File sinh ra là **types, không phải hàm gọi API**. Hàm gọi nằm ở `modules/<module>/api/*.api.ts`
  và dùng `shared/api/http-client.ts`. Dùng type từ file này làm kiểu trả về/đầu vào của hàm đó.
- Đừng sửa tay `api-models.ts`; sửa DTO ở backend rồi chạy `sync`.
- Các model không thuộc lựa chọn (`--models`, `--tag`) không được sinh ra. Nếu FE cần thêm model,
  chạy `sync --all` hoặc `sync --models <tên>`.
- Dữ liệu mẫu trong `generated/mocks/*.json` là **file dữ liệu**, chưa tự nối vào FE. Hiện FE đọc mock từ
  `modules/<module>/mocks` (`VITE_API_MODE=mock`); muốn dùng file này thì cần một bước nối riêng.

---

## 7. Giới hạn

- Dữ liệu mẫu chỉ tuân theo những gì **schema mô tả**. Quy tắc ở tầng service (vd. `endDate > startDate`,
  số ngày phép còn lại, thứ tự duyệt) không có trong OpenAPI → dùng `--set`, hoặc khai báo ràng buộc trong DTO
  (`[Range]`, `[StringLength]`...) để schema thể hiện được.
- DTO **tự tham chiếu** (vd. cây phòng ban chứa chính nó) được cắt tại điểm lặp: giá trị tại đó là `null`.
- Response/body **inline** (không phải component, vd. `Dictionary` trả thẳng từ endpoint) không có tên
  nên không sinh được model. Cách xử lý: đặt thành DTO có tên.
- Chỉ đọc **JSON**. Contract YAML trong `onboarding/docs/api/openapi.yaml` phải chuyển sang JSON trước khi dùng `--source`.
- Backend hiện **chưa build được** (lỗi NU1605 về downgrade `Microsoft.Extensions.AI.Abstractions` và
  lỗi CS1929 trong `HRM.ServiceDefaults`), nên lệnh `sync` trực tiếp từ backend chưa chạy được cho đến khi sửa.
  Có thể tạm thời lấy schema từ file JSON.
