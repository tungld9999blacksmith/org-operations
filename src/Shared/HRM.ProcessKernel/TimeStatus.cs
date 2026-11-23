namespace HRM.ProcessKernel;

/// <summary>
/// Trạng thái thời gian do server tính (BR-ONB-20, BR-OFB-17, ADR-006). Tên khớp enum <c>TimeStatus</c> trong openapi.yaml.
/// Không lưu xuống CSDL: tính khi đọc từ hạn, thời điểm hoàn thành và đồng hồ máy chủ.
/// </summary>
public enum TimeStatus
{
    OnTrack,
    DueSoon,
    Overdue,
    DoneOnTime,
    DoneLate,
}
