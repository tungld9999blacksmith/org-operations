namespace HRM.Platform.Abstractions.AI;

/// <summary>Che dữ liệu nhạy cảm trước khi gửi model (NFR-AI-02). Không che được thì trả <c>null</c> và không gửi.</summary>
public interface IDataMasker
{
    string? Mask(string text);
}
