import * as React from "react"
import { Dialog as DialogPrimitive } from "@base-ui/react/dialog"
import { cn } from "cn"
import { XIcon } from "lucide-react"

import { Button } from "@/shared/components/ui/button"

type SheetProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  title: React.ReactNode
  description?: React.ReactNode
  footer?: React.ReactNode
  width?: number
  children: React.ReactNode
}

/** Right-side drawer (480 wide by default), fixed header and footer, body scrolls separately. */
function Sheet({ open, onOpenChange, title, description, footer, width = 480, children }: SheetProps) {
  return (
    <DialogPrimitive.Root open={open} onOpenChange={(o) => onOpenChange(o)}>
      <DialogPrimitive.Portal>
        <DialogPrimitive.Backdrop className="fixed inset-0 z-50 bg-black/40 data-open:animate-in data-open:fade-in-0 data-closed:animate-out data-closed:fade-out-0" />
        <DialogPrimitive.Popup
          style={{ width: `min(${width}px, 100vw)` }}
          className={cn(
            "fixed inset-y-0 right-0 z-50 flex flex-col bg-bg1 text-fg1 shadow-sh28 outline-none",
            "duration-200 data-open:animate-in data-open:slide-in-from-right data-closed:animate-out data-closed:slide-out-to-right",
          )}
        >
          <div className="flex items-start gap-3 border-b border-stroke2 px-5 py-4">
            <div className="min-w-0 flex-1">
              <DialogPrimitive.Title className="hrm-subtitle1">{title}</DialogPrimitive.Title>
              {description && <DialogPrimitive.Description className="hrm-caption mt-0.5">{description}</DialogPrimitive.Description>}
            </div>
            <DialogPrimitive.Close render={<Button variant="ghost" size="icon" aria-label="Close" />}>
              <XIcon />
            </DialogPrimitive.Close>
          </div>
          <div className="flex min-h-0 flex-1 flex-col gap-4 overflow-y-auto px-5 py-4">{children}</div>
          {footer && <div className="flex justify-end gap-2 border-t border-stroke2 px-5 py-3">{footer}</div>}
        </DialogPrimitive.Popup>
      </DialogPrimitive.Portal>
    </DialogPrimitive.Root>
  )
}

export { Sheet }
