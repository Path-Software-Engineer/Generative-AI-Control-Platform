namespace GenerativeAI.Control.Domain.GanProgress;

public sealed class GanConceptCard
{
    private GanConceptCard() { }

    public GanConceptCard(
        Guid id,
        string slug,
        string role,
        string title,
        string description,
        string trainingResponsibility,
        string interpretationBoundary,
        int displayOrder,
        string version)
    {
        if (id == Guid.Empty) throw new ArgumentException("A concept card requires an identifier.", nameof(id));
        if (string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Concept slug, role and title are required.");
        }
        if (string.IsNullOrWhiteSpace(description) || string.IsNullOrWhiteSpace(trainingResponsibility) || string.IsNullOrWhiteSpace(interpretationBoundary))
        {
            throw new ArgumentException("Concept description, responsibility and boundary are required.");
        }
        if (string.IsNullOrWhiteSpace(version)) throw new ArgumentException("A concept version is required.", nameof(version));
        ArgumentOutOfRangeException.ThrowIfLessThan(displayOrder, 1);

        Id = id;
        Slug = slug.Trim().ToLowerInvariant();
        Role = role.Trim();
        Title = title.Trim();
        Description = description.Trim();
        TrainingResponsibility = trainingResponsibility.Trim();
        InterpretationBoundary = interpretationBoundary.Trim();
        DisplayOrder = displayOrder;
        Version = version.Trim();
    }

    public Guid Id { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string TrainingResponsibility { get; private set; } = string.Empty;
    public string InterpretationBoundary { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }
    public string Version { get; private set; } = string.Empty;
}
