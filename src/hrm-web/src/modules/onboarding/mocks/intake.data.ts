import type { IntakeSamples } from "@/shared/process-engine/config"

/** Sample intake results from the prototype (hr.html). All people are fictional. */
export const PEOPLE_DEPTS = ["Human Resources", "Accounting", "Software Development", "Infrastructure", "Quality Assurance", "Design"]

export const INTAKE_SAMPLES: IntakeSamples = {
  system: {
    text: "Found 2 candidates who accepted an offer and are not in any process:",
    rows: [
      { name: "Lê Quang Vinh", title: "Data Engineer", dept: "Software Development", manager: "Trần Thị Bình", source: "eHiring" },
      { name: "Trịnh Hoài An", title: "Test Specialist", dept: "Quality Assurance", manager: "Phan Quốc Bảo", source: "eHiring" },
    ],
  },
  excel: [
    { name: "Vương Thảo Vy", title: "Administration Specialist", dept: "Human Resources", source: "Excel" },
    { name: "Kiều Văn Đạt", title: "Infrastructure Engineer", dept: "Infrastructure", source: "Excel" },
    { name: "Mạc Ngọc Bích", title: "Accountant", dept: "Accounting", source: "Excel" },
  ],
  ocr: {
    file: "CV_Ta_Minh_Khoi.pdf",
    text: "• Email khoi.ta@example.com · 95%\n• Phone 0912 000 111 · 93%\nThe department could not be read clearly (60%); complete it after adding. The CV file is stored in the personal case, not in the shared library.",
    rows: [{ name: "Tạ Minh Khôi", title: "Software Engineer", dept: "", source: "OCR", hint: "Full name 98% · Job title 91%" }],
  },
  paste: "Đào Minh Quân - Software Engineer - Software Development\nPhí Thu Hà - Accounting Specialist - Accounting",
}
