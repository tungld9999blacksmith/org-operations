namespace HRM.SharedKernel;

/// <summary>Business error. <see cref="Code"/> comes from <see cref="ErrorCodes"/>; <see cref="Target"/> has the form "step:12", "person:5".</summary>
public sealed record Error(string Code, string Message, string? Target = null);
