namespace HRM.Platform.Abstractions.AI;

/// <summary>Masks sensitive data before sending to the model (NFR-AI-02). If masking fails, returns <c>null</c> and nothing is sent.</summary>
public interface IDataMasker
{
    string? Mask(string text);
}
