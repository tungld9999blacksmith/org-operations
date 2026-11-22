import * as React from "react"
import { cn } from "cn"

/** Ô nhập theo quy định HRM: cao 36, bo 4, viền dưới đậm, focus vạch sapphire. */
function Input({ className, ...props }: React.ComponentProps<"input">) {
  return <input data-slot="input" className={cn("hrm-field-input", className)} {...props} />
}

function Textarea({ className, ...props }: React.ComponentProps<"textarea">) {
  return <textarea data-slot="textarea" className={cn("hrm-field-input", className)} {...props} />
}

/** Select gốc của trình duyệt: đơn giản, truy cập tốt, đủ cho danh sách ngắn. */
function NativeSelect({ className, ...props }: React.ComponentProps<"select">) {
  return <select data-slot="native-select" className={cn("hrm-field-input pr-7", className)} {...props} />
}

type FieldProps = {
  label: React.ReactNode
  htmlFor?: string
  hint?: React.ReactNode
  error?: React.ReactNode
  required?: boolean
  className?: string
  children: React.ReactNode
}

/** Nhãn luôn nằm trên ô; lỗi Caption 1 bên dưới, nói rõ cách sửa. */
function Field({ label, htmlFor, hint, error, required, className, children }: FieldProps) {
  return (
    <div className={cn("flex min-w-0 flex-col gap-1", className)}>
      <label htmlFor={htmlFor} className="text-[12px] leading-4 font-semibold text-fg2">
        {label}
        {required && <span className="ml-0.5 text-err-fg">*</span>}
      </label>
      {children}
      {hint && !error && <span className="hrm-caption">{hint}</span>}
      {error && (
        <span role="alert" className="text-[12px] leading-4 text-err-fg">
          {error}
        </span>
      )}
    </div>
  )
}

function Checkbox({ className, ...props }: Omit<React.ComponentProps<"input">, "type">) {
  return <input type="checkbox" className={cn("size-4 shrink-0 accent-[var(--brand)]", className)} {...props} />
}

export { Input, Textarea, NativeSelect, Field, Checkbox }
