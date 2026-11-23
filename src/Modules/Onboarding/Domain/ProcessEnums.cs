namespace HRM.Onboarding.Domain;

/// <summary>Loại process: một người hoặc một đợt (nhiều người cùng D0). Khớp <c>ProcessType</c> trong openapi.yaml.</summary>
internal enum ProcessType
{
    Single,
    Batch,
}

/// <summary>Trạng thái process: <c>DRAFT → RUNNING → DONE</c> (ENT-ONB-001 mục 8). Không quay lại DRAFT.</summary>
internal enum ProcessStatus
{
    Draft,
    Running,
    Done,
}

internal enum PersonStatus
{
    Active,
    Removed,
}

/// <summary>Nguồn nhập người mới. Khớp <c>PersonWrite.source</c> trong openapi.yaml.</summary>
internal enum PersonSource
{
    Ehiring,
    Excel,
    Ocr,
    Paste,
    Manual,
}

/// <summary>Giai đoạn của chặng (BEFORE, DAY1, WEEK1).</summary>
internal enum StepPhase
{
    Before,
    Day1,
    Week1,
}

/// <summary>Nhóm giá trị khác nhau theo người (BR-ONB-18).</summary>
internal enum VariantKind
{
    Device,
    Logistics,
    Documents,
    Department,
}

/// <summary>Bên thực hiện việc chuẩn bị.</summary>
internal enum PrepAssigneeType
{
    Hr,
    User,
    Dept,
    NewHire,
}

/// <summary>Trạng thái hồ sơ của một người mới. Chỉ có <c>PREPARING</c> ở bản này; đóng hồ sơ thuộc sprint sau.</summary>
internal enum CaseStatus
{
    Preparing,
}
