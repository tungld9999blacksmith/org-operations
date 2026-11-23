using HRM.SharedKernel;

namespace HRM.Onboarding.Common;

/// <summary>Lỗi dùng chung của các slice. Thông điệp tiếng Việt, nói rõ việc cần làm.</summary>
internal static class OnboardingErrors
{
    public static Error ProcessNotFound(long processId) =>
        new(ErrorCodes.ResourceNotFound, $"Không tìm thấy process {processId}.", null);

    public static Error PersonNotFound(long personId) =>
        new(ErrorCodes.ResourceNotFound, $"Không tìm thấy người mới {personId} trong process.", null);

    public static Error StepNotFound(long stepId) =>
        new(ErrorCodes.ResourceNotFound, $"Không tìm thấy chặng {stepId} trong process.", null);

    public static Error PrepTaskNotFound(long prepTaskId) =>
        new(ErrorCodes.ResourceNotFound, $"Không tìm thấy việc chuẩn bị {prepTaskId}.", null);

    /// <summary>Khoá lạc quan: client gửi <c>version</c> cũ (ADR-013).</summary>
    public static Error VersionChanged(int expected, int actual) =>
        new(ErrorCodes.BusinessConflict,
            $"Dữ liệu đã thay đổi (version gửi {expected}, hiện tại {actual}). Tải lại trang và thử lại.",
            "version");

    /// <summary>Chuyển lỗi của một Result sang kiểu Result khác, giữ nguyên mã và thông điệp.</summary>
    public static Result<T> Forward<T>(Result source) =>
        Result<T>.Failure(source.ErrorCode ?? ErrorCodes.InternalServerError, source.Errors.ToArray());
}
