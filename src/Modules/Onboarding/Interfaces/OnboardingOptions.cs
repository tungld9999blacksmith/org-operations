using System.ComponentModel.DataAnnotations;

namespace HRM.Onboarding.Interfaces;

/// <summary>
/// Tham số nghiệp vụ đổi được, đọc từ section <c>Onboarding</c> trong appsettings (không bí mật).
/// Giá trị mặc định là đề xuất, chưa được HR xác nhận (xem BR-ONB-03, BR-ONB-20).
/// </summary>
public sealed class OnboardingOptions
{
    public const string SectionName = "Onboarding";

    /// <summary>Múi giờ hiển thị và tính hạn (HH:mm theo giờ địa phương).</summary>
    [Required]
    public string TimeZoneId { get; set; } = "Asia/Ho_Chi_Minh";

    /// <summary>Giờ hạn mặc định khi chặng không có giờ kết thúc (BR-ONB-20: 17:30).</summary>
    [Required]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$")]
    public string DefaultDeadline { get; set; } = "17:30";

    /// <summary>
    /// Khoảng "sắp đến hạn" (BR-ONB-20 còn mở; đề xuất 2 giờ cho việc có giờ cụ thể).
    /// </summary>
    public TimeSpan DueSoonWindow { get; set; } = TimeSpan.FromHours(2);
}
