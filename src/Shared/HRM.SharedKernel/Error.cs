namespace HRM.SharedKernel;

/// <summary>Lỗi nghiệp vụ. <see cref="Code"/> lấy từ <see cref="ErrorCodes"/>; <see cref="Target"/> dạng "step:12", "person:5".</summary>
public sealed record Error(string Code, string Message, string? Target = null);
