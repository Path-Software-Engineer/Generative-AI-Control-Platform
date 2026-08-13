namespace GenerativeAI.Control.Domain.Catalog;

public enum EditorialStatus
{
    Draft = 0,
    Published = 1,
    Retired = 2
}

public sealed class ModelNote
{
    private ModelNote() { }

    public ModelNote(
        Guid id,
        Guid familyId,
        string slug,
        string title,
        string summary,
        string interpretationBoundary,
        string version,
        int displayOrder,
        EditorialStatus status,
        DateTimeOffset publishedAt)
    {
        if (id == Guid.Empty || familyId == Guid.Empty) throw new ArgumentException("Note and family identifiers are required.");
        if (string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(title)) throw new ArgumentException("A note slug and title are required.");
        if (status == EditorialStatus.Published && publishedAt == default) throw new ArgumentException("A published note requires a publication timestamp.");

        Id = id;
        FamilyId = familyId;
        Slug = slug.Trim().ToLowerInvariant();
        Title = title.Trim();
        Summary = summary.Trim();
        InterpretationBoundary = interpretationBoundary.Trim();
        Version = version.Trim();
        DisplayOrder = displayOrder;
        Status = status;
        PublishedAt = publishedAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }
    public Guid FamilyId { get; private set; }
    public ModelFamily? Family { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
    public string InterpretationBoundary { get; private set; } = string.Empty;
    public string Version { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }
    public EditorialStatus Status { get; private set; }
    public DateTimeOffset PublishedAt { get; private set; }
    public IReadOnlyCollection<ModelNoteStage> Stages => _stages.AsReadOnly();
    public IReadOnlyCollection<ArtifactReference> Artifacts => _artifacts.AsReadOnly();

    private readonly List<ModelNoteStage> _stages = [];
    private readonly List<ArtifactReference> _artifacts = [];
}
