# Quy ước viết code frontend

Tài liệu này là quy ước cho code TypeScript và React trong `hrm/src/hrm-web`. Quy tắc giao diện (màu, token, trạng thái ticket, component, layout) nằm ở [../../../../CLAUDE.md](../../../../CLAUDE.md) và [../../../src/hrm-web/CLAUDE.md](../../../src/hrm-web/CLAUDE.md); tài liệu này không lặp lại chúng.

Nguyên tắc: code phải được ESLint và `tsc -b` chấp nhận. Chạy `npm run lint` và `npx tsc -b` trước khi commit.

## 1. TypeScript

- **Strict mode**: `tsconfig.app.json` bật `noUnusedLocals`, `noUnusedParameters`, `noFallthroughCasesInSwitch`, `erasableSyntaxOnly`. Không dùng `any`; dùng `unknown` rồi thu hẹp kiểu.
- **Import kiểu rõ ràng**: `verbatimModuleSyntax` bật, nên import chỉ để dùng làm kiểu phải viết `import type`.

  ```ts
  import type { Process, Step } from "@/shared/process-engine/types"
  ```

- **Không dùng enum của TypeScript** (`erasableSyntaxOnly`). Dùng union của chuỗi hoặc object `as const`.

  ```ts
  export type TimeStatus = "ON_TRACK" | "DUE_SOON" | "OVERDUE" | "DONE_ON_TIME" | "DONE_LATE"
  ```

  Giá trị khớp tên trong API (SNAKE_UPPER), xem [../../../backend/guide/api.md](../../backend/guide/api.md).

- **Không ép kiểu để bỏ lỗi**: `as` chỉ dùng khi có lý do và có comment ngắn. Thay bằng thu hẹp kiểu khi được.
- **Non-null `!`**: chỉ dùng khi chắc chắn (ví dụ `document.getElementById("root")!` trong `main.tsx`). Chỗ khác dùng kiểm tra rõ ràng.
- **Đường dẫn import**: dùng alias `@/` (trỏ tới `src/`) cho mọi import nội bộ. Không dùng `../../..`.

## 2. Thứ tự import

Nhóm theo thứ tự, cách nhau một dòng trống:

1. Thư viện ngoài: `react`, `react-router-dom`, `lucide-react`, `cn`…
2. Alias nội bộ `@/…`: component, hook, lib, config, mocks.
3. Import kiểu (`import type`) đặt trong nhóm tương ứng.

Ví dụ thực tế, từ `onboarding-dashboard-page.tsx`:

```ts
import * as React from "react"
import { Link, useNavigate } from "react-router-dom"
import { AlertTriangle, Check, Plus, Search } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { PageHeader } from "@/shared/components/primitives"
import { useToast } from "@/shared/components/toast"
```

## 3. Component React

- **Component là hàm**, export có tên. Không dùng `React.FC`; khai báo kiểu props trực tiếp.

  ```tsx
  export function StatusBadge({ status }: { status: CaseState }) {
    return <span className="…">{label(status)}</span>
  }
  ```

- **Một component chính mỗi file**, trừ khi các component phụ chỉ dùng nội bộ và rất nhỏ.
- **File chỉ export component** (luật `react-refresh/only-export-components`). Hằng số, hàm tiện ích, hook đặt ở file khác. Nếu buộc phải export khác, thêm `// eslint-disable-next-line react-refresh/only-export-components` ngay trên dòng đó, như `toast.tsx` đang làm cho `useToast`.
- **Props**: đặt tên rõ nghĩa; dùng `children` cho nội dung lồng; dùng `className` để nhận class thêm, gộp bằng `cn`.
- **Hook phải ở đầu component**, không gọi trong `if`, vòng lặp hay sau `return`. ESLint `react-hooks` kiểm việc này.
- **`useEffect` hạn chế**: dữ liệu dẫn xuất tính trong render, không đưa vào state. Sự kiện đặt trong handler.
- **Danh sách**: `key` là id ổn định, không dùng chỉ số mảng khi danh sách có thể đổi thứ tự.

## 4. Đặt tên

| Thứ | Quy ước | Ví dụ |
|---|---|---|
| Biến, hàm | camelCase | `fmtDate`, `caseStats` |
| Component, type, interface | PascalCase | `PageHeader`, `ProcessDetail` |
| Hằng số module | UPPER_SNAKE | `SOON_WORKING_DAYS`, `API_CONFIG` |
| Giá trị trạng thái (enum dạng chuỗi) | UPPER_SNAKE khớp API | `"ON_TRACK"` |
| Biến `boolean` | tiền tố `is`, `has`, `can`, `show` | `isOpen`, `showAi` |
| Handler sự kiện | `handle` + hành động | `handleSubmit` |
| File | kebab-case | `process-editor-page.tsx` |

Biến một chữ (`d`, `s`) chỉ dùng trong biểu thức ngắn (callback `map`, `filter`). Ngoài ra đặt tên đầy đủ.

## 5. Màu và token

Không viết mã hex trong component. Mọi màu lấy từ token trong `styles/index.css`, dùng qua class Tailwind đã ánh xạ.

| Dùng | Class | Biến |
|---|---|---|
| Nền trang, nền card | `bg-bg2`, `bg-bg1` | `--bg1…4` |
| Chữ chính, phụ | `text-fg1`, `text-fg2`, `text-fg3` | `--fg1…3` |
| Divider border | `border-stroke2` | `--stroke2` |
| Input border, outline button | `border-stroke1` | `--stroke1` |
| Hành động chính (violet) | `bg-brand`, `hover:bg-brand-hover` | `--brand` |
| Mục đang chọn | `bg-brand-bg2`, `text-brand-fg` | `--brand-bg2`, `--brand-fg` |
| Thông tin, AI, focus (sapphire) | `text-sapphire-fg`, `bg-sapphire-tint` | `--sapphire-*` |
| Thành công | `text-ok-fg`, `bg-ok-bg` | `--ok-*` |
| Cảnh báo | `text-warn-fg`, `bg-warn-bg` | `--warn-*` |
| Lỗi | `text-err-fg`, `bg-err-bg`, `border-err-bd` | `--err-*` |

Quy tắc nhanh (đầy đủ ở CLAUDE.md):

- Violet là hành động chính: mỗi màn chỉ một nút chính. Hành động khác dùng `variant="outline"` hoặc `"ghost"`.
- Lỗi dùng `err`, không dùng violet hay sapphire.
- Trạng thái không chỉ bằng màu: luôn có icon và chữ.

Chữ kích thước theo lớp `hrm-*` trong `index.css`: `hrm-title2`, `hrm-title3`, `hrm-subtitle1`, `hrm-subtitle2`, `hrm-caption`. Không đặt `text-[13px]` tuỳ ý.

## 6. Tiếng Việt

- Mọi chuỗi hiển thị bằng tiếng Việt có đủ dấu. Đừng viết không dấu trong giao diện.
- Câu ngắn, bắt đầu bằng động từ: "Gửi duyệt", "Từ chối", "Yêu cầu bổ sung".
- Thông báo lỗi nói việc cần làm: "Chọn ngày kết thúc sau ngày bắt đầu."
- Ngày `dd/mm/yyyy`, giờ 24h: dùng `fmtDate`, `fmtTime`, `fmtDayMonth` trong `shared/lib/dates.ts`. Không tự ghép chuỗi ngày.
- Số trong bảng và lịch: `font-variant-numeric: tabular-nums` (lớp Tailwind `tabular-nums`).
- Không dùng lorem ipsum. Dữ liệu mẫu phải theo nghiệp vụ HR.

## 7. Truy cập (a11y)

- Mọi ô nhập có `label` gắn bằng `htmlFor`/`id`.
- Nút chỉ có icon phải có `aria-label`.
- Vùng bấm tối thiểu 36px chiều cao.
- Mọi phần tử tương tác có trạng thái focus nhìn thấy được (`focus-visible`).
- Thông báo động dùng vùng `aria-live`, như `ToastProvider` đã làm.
- Điều hướng bằng bàn phím được theo thứ tự đọc.

## 8. Ranh giới và dữ liệu

- Không `fetch` trong component. Dùng hook (xem [api-integration.md](api-integration.md)).
- Không đặt quyền hay hạn trong frontend. Đọc từ API (`timeStatus`, quyền của người gọi).
- Không đưa bí mật vào `VITE_*`: biến này đi vào bundle và có thể đọc được.
- Không lưu dữ liệu cá nhân vào `localStorage` hay log console. Xem [../../../backend/guide/security-pii.md](../../backend/guide/security-pii.md).

## 9. Chuỗi lỗi và xử lý

- Lỗi API là `ApiError` (`shared/api/problem-details.ts`). Lấy `errorCode` để quyết định thông báo, không so khớp chuỗi `detail`.
- Lỗi 422 có `violations[]`: hiển thị từng vi phạm gần đúng trường hoặc chặng.
- Lỗi 409 `BUSINESS_CONFLICT` (khoá lạc quan): tải lại dữ liệu rồi báo người dùng.
- Lỗi 500: thông báo chung, kèm `traceId` để tra cứu.

Xem chi tiết và ví dụ ở [api-integration.md](api-integration.md).

## 10. Viết comment

- Comment bằng tiếng Việt cho nghiệp vụ, tiếng Anh cho quy tắc kỹ thuật, nhất quán với code hiện có.
- Ghi **vì sao**, không ghi **làm gì**. Tên tốt thay cho comment mô tả thao tác.
- Đánh dấu việc chờ quyết định bằng mã (Q-xx, TD-xx) đã có trong tài liệu dự án.
