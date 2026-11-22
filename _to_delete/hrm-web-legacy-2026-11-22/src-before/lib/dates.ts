/** Tiện ích ngày giờ dùng chung. Hạn tính theo ngày làm việc (bỏ thứ Bảy, Chủ nhật). */

export const WEEKDAY_SHORT = ["CN", "T2", "T3", "T4", "T5", "T6", "T7"] as const
export const WEEKDAY_LONG = ["Chủ nhật", "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy"] as const

const pad = (n: number) => String(n).padStart(2, "0")

/** dd/mm/yyyy */
export const fmtDate = (d: Date) => `${pad(d.getDate())}/${pad(d.getMonth() + 1)}/${d.getFullYear()}`
/** dd/mm */
export const fmtDayMonth = (d: Date) => `${pad(d.getDate())}/${pad(d.getMonth() + 1)}`
/** HH:mm */
export const fmtTime = (d: Date) => `${pad(d.getHours())}:${pad(d.getMinutes())}`
/** yyyy-mm-dd (giá trị cho input type=date) */
export const toIso = (d: Date) => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
export const fromIso = (s: string) => {
  const [y, m, d] = s.split("-").map(Number)
  return new Date(y, m - 1, d)
}

export const isWeekend = (d: Date) => d.getDay() === 0 || d.getDay() === 6

/** Cộng n ngày làm việc (n có thể âm). */
export function addWorkingDays(base: Date, n: number): Date {
  const d = new Date(base)
  const step = n < 0 ? -1 : 1
  let left = Math.abs(n)
  while (left > 0) {
    d.setDate(d.getDate() + step)
    if (!isWeekend(d)) left--
  }
  return d
}

/** Số ngày làm việc từ a (không tính) tới b (tính). */
export function workingDaysBetween(a: Date, b: Date): number {
  const d = new Date(a)
  let n = 0
  while (d < b) {
    d.setDate(d.getDate() + 1)
    if (!isWeekend(d)) n++
  }
  return n
}

/** Gắn giờ "HH:mm" vào ngày. */
export function atTime(day: Date, hhmm: string | undefined, fallback = "17:30"): Date {
  const [h, m] = (hhmm || fallback).split(":").map(Number)
  const d = new Date(day)
  d.setHours(h, m || 0, 0, 0)
  return d
}

/** "D-3", "D0", "D+5" hoặc "LWD-3"… */
export const dayLabel = (offset: number, anchor = "D") => (offset === 0 ? (anchor === "D" ? "D0" : anchor) : `${anchor}${offset > 0 ? "+" : ""}${offset}`)

/** Viết thường, bỏ dấu tiếng Việt để tìm kiếm. */
export const normalize = (s: string) =>
  s
    .toLowerCase()
    .normalize("NFD")
    .replace(/[̀-ͯ]/g, "")
    .replace(/đ/g, "d")
    .trim()

export const initials = (name: string) =>
  name
    .split(" ")
    .filter(Boolean)
    .map((w) => w[0])
    .slice(-2)
    .join("")
    .toUpperCase()
