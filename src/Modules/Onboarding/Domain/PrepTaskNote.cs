namespace HRM.Onboarding.Domain;

/// <summary>Note on a preparation task (<c>onb_prep_note</c>).</summary>
internal sealed class PrepTaskNote : Entity
{
    public const int MaxLength = 1000;

    private PrepTaskNote() { }

    internal PrepTaskNote(string text, long authorId, DateTimeOffset at)
    {
        Text = text.Trim();
        AuthorId = authorId;
        At = at;
    }

    public string Text { get; private set; } = string.Empty;
    public long AuthorId { get; private set; }
    public DateTimeOffset At { get; private set; }
}
