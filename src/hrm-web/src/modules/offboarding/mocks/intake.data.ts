import type { IntakeSamples } from "@/shared/process-engine/config"

/** Sample intake results for the offboarding editor. All people are fictional. */
export const PEOPLE_DEPTS = ["Human Resources", "Accounting", "Software Development", "Infrastructure", "Quality Assurance", "Design", "Sales", "Operations"]

export const INTAKE_SAMPLES: IntakeSamples = {
  system: {
    text: "Found 1 approved resignation request that is not in any case:",
    rows: [{ name: "Tống Gia Hân", title: "Design Specialist", dept: "Design", manager: "Nguyễn Đức Hùng", source: "Resignation request" }],
  },
  excel: [
    { name: "Lưu Bá Tùng", title: "Infrastructure Engineer", dept: "Infrastructure", source: "Excel" },
    { name: "Châu Mỹ Duyên", title: "Accountant", dept: "Accounting", source: "Excel" },
  ],
  ocr: {
    file: "Don_nghi_viec_Tong_Gia_Han.pdf",
    text: "• HR must check the request date and reason for leaving against the original.\nThe department could not be read clearly; complete it after adding.",
    rows: [{ name: "Tống Gia Hân", title: "Design Specialist", dept: "", source: "OCR", hint: "Full name 97% · Job title 90%" }],
  },
  paste: "Lưu Bá Tùng - Infrastructure Engineer - Infrastructure\nChâu Mỹ Duyên - Accountant - Accounting",
}
