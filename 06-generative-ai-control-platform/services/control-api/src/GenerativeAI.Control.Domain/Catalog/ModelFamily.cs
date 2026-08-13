namespace GenerativeAI.Control.Domain.Catalog;

public sealed class ModelFamily
{
    private ModelFamily() { }

    public ModelFamily(
        Guid id,
        string slug,
        string name,
        string summary,
        string coreMechanism,
        string accent,
        int displayOrder,
        string version,
        DateTimeOffset publishedAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("A model family requires an identifier.", nameof(id));
        if (string.IsNullOrWhiteSpace(slug)) throw new ArgumentException("A slug is required.", nameof(slug));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A name is required.", nameof(name));
        ArgumentOutOfRangeException.ThrowIfLessThan(displayOrder, 1);

        Id = id;
        Slug = slug.Trim().ToLowerInvariant();
        Name = name.Trim();
        Summary = summary.Trim();
        CoreMechanism = coreMechanism.Trim();
        Accent = accent.Trim();
        DisplayOrder = displayOrder;
        Version = version.Trim();
        PublishedAt = publishedAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
    public string CoreMechanism { get; private set; } = string.Empty;
    public string Accent { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }
    public string Version { get; private set; } = string.Empty;
    public DateTimeOffset PublishedAt { get; private set; }
    public IReadOnlyCollection<ModelNote> Notes => _notes.AsReadOnly();

    private readonly List<ModelNote> _notes = [];
}
