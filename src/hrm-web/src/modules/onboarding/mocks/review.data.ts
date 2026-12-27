/** Sample OCR results for the document review screen (P-ONB-06). kind: 1 identity (always confirm), 0 normal, 2 free text. */
export type OcrField = { key: string; label: string; value: string; confidence: number; kind: 0 | 1 | 2; box: { l: number; t: number; w: number; h: number } }
export type ReviewDoc = { code: string; name: string; fields: OcrField[] }

/** Autofill threshold (configurable, waiting for Q-06). */
export const AUTO_FILL_THRESHOLD = 85

const F = (key: string, label: string, value: string, confidence: number, kind: 0 | 1 | 2, box: [number, number, number, number]): OcrField => ({
  key,
  label,
  value,
  confidence,
  kind,
  box: { l: box[0], t: box[1], w: box[2], h: box[3] },
})

export const REVIEW: Record<string, ReviewDoc[]> = {
  "ONB-2611-014": [
    {
      code: "DOC-01",
      name: "CCCD",
      fields: [
        F("hoTen", "Full name", "PHẠM THU TRANG", 99, 1, [40, 22, 40, 9]),
        F("so", "Identity number", "001195012345", 98, 1, [40, 34, 34, 9]),
        F("dob", "Date of birth", "14/03/1995", 97, 1, [40, 46, 22, 9]),
        F("gt", "Gender", "Female", 99, 0, [66, 46, 12, 9]),
        F("que", "Place of origin", "Hai Hau Commune, Nam Dinh", 90, 0, [40, 58, 44, 9]),
        F("tru", "Permanent residence", "12 Lane 45 Hao Nam, O Cho Dua, Dong Da, Hanoi", 72, 0, [40, 70, 56, 12]),
        F("han", "Valid until", "14/03/2035", 96, 0, [6, 86, 26, 8]),
      ],
    },
    {
      code: "DOC-03",
      name: "University degree",
      fields: [
        F("hoTen", "Full name", "Phạm Thu Trang", 98, 1, [40, 30, 36, 9]),
        F("dob", "Date of birth", "14/08/1995", 94, 1, [40, 42, 22, 9]),
        F("truong", "University", "National Economics University", 92, 0, [40, 14, 54, 10]),
        F("nganh", "Major", "Human Resource Management", 95, 0, [40, 54, 34, 9]),
        F("xl", "Classification", "Good", 89, 0, [40, 66, 14, 9]),
        F("nam", "Graduation year", "2017", 97, 0, [60, 66, 14, 9]),
        F("sh", "Degree number", "KTQD-17-04512", 81, 0, [6, 86, 30, 8]),
      ],
    },
    {
      code: "DOC-02",
      name: "Curriculum vitae",
      fields: [
        F("hoTen", "Full name", "Phạm Thu Trang", 99, 1, [40, 16, 36, 9]),
        F("dob", "Date of birth", "14/03/1995", 96, 1, [40, 28, 22, 9]),
        F("dc", "Contact address", "12 Lane 45 Hao Nam, Dong Da, Hanoi", 88, 0, [40, 40, 54, 9]),
        F("qt", "Work history", "", 0, 2, [6, 56, 88, 36]),
      ],
    },
    {
      code: "DOC-10",
      name: "Bank account",
      fields: [
        F("chu", "Account holder", "PHAM THU TRANG", 97, 1, [40, 24, 36, 9]),
        F("stk", "Account number", "19034567890123", 96, 1, [40, 36, 40, 9]),
        F("nh", "Bank", "Techcombank", 99, 0, [40, 48, 30, 9]),
        F("cn", "Branch", "Hoan Kiem", 79, 0, [40, 60, 24, 9]),
      ],
    },
  ],
  "ONB-2611-011": [
    {
      code: "DOC-03",
      name: "University degree",
      fields: [
        F("hoTen", "Full name", "Nguyễn Hoàng Nam", 99, 1, [40, 30, 38, 9]),
        F("dob", "Date of birth", "22/07/1999", 97, 1, [40, 42, 22, 9]),
        F("truong", "University", "Hanoi University of Science and Technology", 96, 0, [40, 14, 50, 10]),
        F("nganh", "Major", "Software Engineering", 95, 0, [40, 54, 34, 9]),
        F("xl", "Classification", "Very good", 93, 0, [40, 66, 14, 9]),
        F("nam", "Graduation year", "2021", 98, 0, [60, 66, 14, 9]),
        F("sh", "Degree number", "BK-21-08877", 90, 0, [6, 86, 30, 8]),
      ],
    },
  ],
}

export type ReviewFlag = { id: string; title: string; detail: string; ai: string; docs: string[]; options: string[] }

/** Mismatch flags. AI does not use the word "forged" (BR-DOC-08). */
export const FLAGS: Record<string, ReviewFlag[]> = {
  "ONB-2611-014": [
    {
      id: "dob",
      title: "Date of birth mismatch",
      detail: "The citizen ID card and curriculum vitae show 14/03/1995; the university degree shows 14/08/1995.",
      ai: "2 of 3 documents show 14/03/1995. OCR may have read 3 as 8, or the degree was printed incorrectly. Check the original university degree on D0.",
      docs: ["DOC-01", "DOC-03", "DOC-02"],
      options: ["14/03/1995 (citizen ID card, curriculum vitae)", "14/08/1995 (university degree)"],
    },
  ],
}
