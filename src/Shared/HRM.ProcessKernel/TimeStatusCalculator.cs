namespace HRM.ProcessKernel;

/// <summary>
/// Tính <see cref="TimeStatus"/> từ hạn, thời điểm hoàn thành và "bây giờ" (đồng hồ máy chủ).
/// Thuần tuý: không đọc đồng hồ hệ thống, không đọc cấu hình. Người gọi truyền <c>now</c> vào.
/// </summary>
public static class TimeStatusCalculator
{
    /// <param name="dueAt">Hạn (UTC).</param>
    /// <param name="completedAt">Thời điểm hoàn thành (UTC), <c>null</c> nếu chưa xong.</param>
    /// <param name="now">Đồng hồ máy chủ (UTC).</param>
    /// <param name="dueSoonWindow">Khoảng "sắp đến hạn" (đề xuất 2 giờ, BR-ONB-20 còn mở, cấu hình).</param>
    public static TimeStatus Calculate(DateTimeOffset dueAt, DateTimeOffset? completedAt, DateTimeOffset now, TimeSpan dueSoonWindow)
    {
        if (completedAt is { } done)
        {
            return done <= dueAt ? TimeStatus.DoneOnTime : TimeStatus.DoneLate;
        }

        if (now > dueAt)
        {
            return TimeStatus.Overdue;
        }

        return dueAt - now <= dueSoonWindow ? TimeStatus.DueSoon : TimeStatus.OnTrack;
    }
}
