import * as React from "react"
import { cn } from "cn"

/** Input following the HRM rules: 36 high, radius 4, strong bottom border, sapphire line on focus. */
function Input({ className, ...props }: React.ComponentProps<"input">) {
  return <input data-slot="input" className={cn("hrm-field-input", className)} {...props} />
}

function Textarea({ className, ...props }: React.ComponentProps<"textarea">) {
  return <textarea data-slot="textarea" className={cn("hrm-field-input", className)} {...props} />
}

/** Native browser select: simple, accessible, good enough for short lists. */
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

/** The label is always above the field; errors use Caption 1 below it and say how to fix them. */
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
