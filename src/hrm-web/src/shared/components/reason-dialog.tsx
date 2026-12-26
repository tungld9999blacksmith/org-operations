import * as React from "react"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { Field, Textarea } from "@/shared/components/ui/field"

type ReasonDialogProps = {
  title: React.ReactNode
  description?: React.ReactNode
  label?: string
  placeholder?: string
  /** Shown when the text is empty. Leave out to make the text optional. */
  requiredMessage?: string
  confirmLabel: string
  destructive?: boolean
  /** Extra fields above the text area. */
  children?: React.ReactNode
  /** Validates the extra fields; return false to keep the dialog open. */
  validate?: () => boolean
  onConfirm: (text: string) => void
  onClose: () => void
}

/** Confirmation dialog with a text reason. Render it only while it is open, so the text starts empty. */
export function ReasonDialog({ title, description, label = "Reason", placeholder, requiredMessage, confirmLabel, destructive, children, validate, onConfirm, onClose }: ReasonDialogProps) {
  const id = React.useId()
  const [text, setText] = React.useState("")
  const [error, setError] = React.useState("")
  const submit = () => {
    const extraOk = validate ? validate() : true
    const missing = !!requiredMessage && !text.trim()
    setError(missing ? requiredMessage : "")
    if (extraOk && !missing) onConfirm(text.trim())
  }
  return (
    <Dialog open onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          {description && <DialogDescription>{description}</DialogDescription>}
        </DialogHeader>
        {children}
        <Field label={label} htmlFor={id} required={!!requiredMessage} error={error}>
          <Textarea id={id} value={text} placeholder={placeholder} onChange={(e) => setText(e.target.value)} aria-invalid={!!error} />
        </Field>
        <DialogFooter>
          <Button variant="ghost" onClick={onClose}>
            Cancel
          </Button>
          <Button variant={destructive ? "destructive" : "default"} onClick={submit}>
            {confirmLabel}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
