namespace GenerativeAI.Control.Domain.Conditioning;

public enum GenerationExecutionMode
{
    ControlledEvidenceReplay = 0
}

public sealed class AdapterRegistration
{
    private AdapterRegistration() { }

    public AdapterRegistration(
        Guid id,
        string slug,
        string name,
        string modelVersion,
        string policyVersion,
        string sourceReference,
        string evidenceBoundary,
        bool isEnabled)
    {
        if (id == Guid.Empty) throw new ArgumentException("An adapter registration requires an identifier.", nameof(id));
        if (string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Adapter slug and name are required.");
        if (string.IsNullOrWhiteSpace(modelVersion) || string.IsNullOrWhiteSpace(policyVersion)) throw new ArgumentException("Adapter model and policy versions are required.");
        if (string.IsNullOrWhiteSpace(sourceReference) || string.IsNullOrWhiteSpace(evidenceBoundary)) throw new ArgumentException("Adapter source and evidence boundary are required.");

        Id = id;
        Slug = slug.Trim().ToLowerInvariant();
        Name = name.Trim();
        ModelVersion = modelVersion.Trim();
        PolicyVersion = policyVersion.Trim();
        SourceReference = sourceReference.Trim();
        EvidenceBoundary = evidenceBoundary.Trim();
        IsEnabled = isEnabled;
    }

    public Guid Id { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public GenerationExecutionMode ExecutionMode { get; private set; } = GenerationExecutionMode.ControlledEvidenceReplay;
    public string ModelVersion { get; private set; } = string.Empty;
    public string PolicyVersion { get; private set; } = string.Empty;
    public string SourceReference { get; private set; } = string.Empty;
    public string EvidenceBoundary { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }
}
