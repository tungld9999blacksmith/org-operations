using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.CreateSession;

/// <summary>Plans an orientation or training session. Operation <c>createSession</c>.</summary>
internal sealed record CreateSessionCommand(
    string Title, DateTimeOffset StartAt, DateTimeOffset EndAt, string? Room, IReadOnlyList<long> CaseIds) : ICommand<SessionResponse>;

internal sealed record SessionBody(
    [property: JsonRequired] string Title, [property: JsonRequired] DateTimeOffset StartAt, [property: JsonRequired] DateTimeOffset EndAt,
    string? Room, IReadOnlyList<long>? CaseIds);
