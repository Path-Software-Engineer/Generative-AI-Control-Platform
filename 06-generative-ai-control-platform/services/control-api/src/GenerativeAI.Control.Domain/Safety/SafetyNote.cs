namespace GenerativeAI.Control.Domain.Safety;

public enum SafetySeverity
{
    Information = 0,
    Caution = 1,
    High = 2
}

public sealed class SafetyNote
{
    private SafetyNote() { }

    public SafetyNote(Guid id, string slug, string title, string risk, string control, string limitation, SafetySeverity severity, string version)
    {
        if (id == Guid.Empty) throw new ArgumentException("A safety note identifier is required.", nameof(id));
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(risk)) throw new ArgumentException("A safety note requires a title and risk statement.");

        Id = id;
        Slug = slug.Trim().ToLowerInvariant();
        Title = title.Trim();
        Risk = risk.Trim();
        Control = control.Trim();
        Limitation = limitation.Trim();
        Severity = severity;
        Version = version.Trim();
    }

    public Guid Id { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Risk { get; private set; } = string.Empty;
    public string Control { get; private set; } = string.Empty;
    public string Limitation { get; private set; } = string.Empty;
    public SafetySeverity Severity { get; private set; }
    public string Version { get; private set; } = string.Empty;
}
