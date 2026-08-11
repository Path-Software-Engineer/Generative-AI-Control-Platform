namespace GenerativeAI.Control.Domain.GanProgress;

public enum GanRunStatus
{
    Registered = 0,
    Reviewed = 1,
    Retired = 2
}

public enum GanEvidenceKind
{
    ControlledReferenceFixture = 0,
    ImportedExperiment = 1
}

public sealed class GanTrainingRun
{
    private GanTrainingRun() { }

    public GanTrainingRun(
        Guid id,
        string slug,
        string name,
        string dataset,
        string architecture,
        int latentDimensions,
        int totalEpochs,
        GanRunStatus status,
        GanEvidenceKind evidenceKind,
        string sourceReference,
        string evidenceBoundary,
        string version,
        DateTimeOffset registeredAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("A GAN training run requires an identifier.", nameof(id));
        if (string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A run slug and name are required.");
        if (string.IsNullOrWhiteSpace(dataset) || string.IsNullOrWhiteSpace(architecture)) throw new ArgumentException("Dataset and architecture descriptions are required.");
        if (string.IsNullOrWhiteSpace(sourceReference) || string.IsNullOrWhiteSpace(evidenceBoundary)) throw new ArgumentException("Source and evidence boundary are required.");
        if (string.IsNullOrWhiteSpace(version)) throw new ArgumentException("A run version is required.", nameof(version));
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status), "Run status must be supported.");
        if (!Enum.IsDefined(evidenceKind)) throw new ArgumentOutOfRangeException(nameof(evidenceKind), "Evidence kind must be supported.");
        ArgumentOutOfRangeException.ThrowIfLessThan(latentDimensions, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(totalEpochs, 1);

        Id = id;
        Slug = slug.Trim().ToLowerInvariant();
        Name = name.Trim();
        Dataset = dataset.Trim();
        Architecture = architecture.Trim();
        LatentDimensions = latentDimensions;
        TotalEpochs = totalEpochs;
        Status = status;
        EvidenceKind = evidenceKind;
        SourceReference = sourceReference.Trim();
        EvidenceBoundary = evidenceBoundary.Trim();
        Version = version.Trim();
        RegisteredAt = registeredAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Dataset { get; private set; } = string.Empty;
    public string Architecture { get; private set; } = string.Empty;
    public int LatentDimensions { get; private set; }
    public int TotalEpochs { get; private set; }
    public GanRunStatus Status { get; private set; }
    public GanEvidenceKind EvidenceKind { get; private set; }
    public string SourceReference { get; private set; } = string.Empty;
    public string EvidenceBoundary { get; private set; } = string.Empty;
    public string Version { get; private set; } = string.Empty;
    public DateTimeOffset RegisteredAt { get; private set; }
    public IReadOnlyCollection<GanLossObservation> LossObservations => _lossObservations.AsReadOnly();
    public IReadOnlyCollection<GanEpochSnapshot> Snapshots => _snapshots.AsReadOnly();
    public IReadOnlyCollection<GanFailureMode> FailureModes => _failureModes.AsReadOnly();

    private readonly List<GanLossObservation> _lossObservations = [];
    private readonly List<GanEpochSnapshot> _snapshots = [];
    private readonly List<GanFailureMode> _failureModes = [];

    public void RegisterLossObservation(GanLossObservation observation)
    {
        ArgumentNullException.ThrowIfNull(observation);
        EnsureOwnedEpoch(observation.TrainingRunId, observation.Epoch, "loss observation");
        if (_lossObservations.Any(existing => existing.Epoch == observation.Epoch)) throw new InvalidOperationException($"Epoch {observation.Epoch} already has a loss observation.");
        _lossObservations.Add(observation);
    }

    public void RegisterSnapshot(GanEpochSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        EnsureOwnedEpoch(snapshot.TrainingRunId, snapshot.Epoch, "snapshot");
        if (_snapshots.Any(existing => existing.Epoch == snapshot.Epoch)) throw new InvalidOperationException($"Epoch {snapshot.Epoch} already has a snapshot.");
        _snapshots.Add(snapshot);
    }

    public void RegisterFailureMode(GanFailureMode failureMode)
    {
        ArgumentNullException.ThrowIfNull(failureMode);
        if (failureMode.TrainingRunId != Id) throw new InvalidOperationException("The failure mode belongs to another GAN run.");
        if (_failureModes.Any(existing => existing.Slug == failureMode.Slug)) throw new InvalidOperationException($"Failure mode '{failureMode.Slug}' is already registered.");
        _failureModes.Add(failureMode);
    }

    private void EnsureOwnedEpoch(Guid trainingRunId, int epoch, string evidenceType)
    {
        if (trainingRunId != Id) throw new InvalidOperationException($"The {evidenceType} belongs to another GAN run.");
        if (epoch > TotalEpochs) throw new InvalidOperationException($"The {evidenceType} epoch exceeds the registered run horizon.");
    }
}
