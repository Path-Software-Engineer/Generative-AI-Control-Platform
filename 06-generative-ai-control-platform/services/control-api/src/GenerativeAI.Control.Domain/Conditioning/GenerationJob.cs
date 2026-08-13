namespace GenerativeAI.Control.Domain.Conditioning;

public enum GenerationJobStatus
{
    Validated = 0,
    Succeeded = 1,
    Cancelled = 2
}

public sealed class GenerationJob
{
    private readonly List<GenerationOutput> _outputs = [];
    private readonly List<SafetyEvaluation> _safetyEvaluations = [];

    private GenerationJob() { }

    public GenerationJob(
        Guid id,
        AdapterRegistration adapterRegistration,
        ConditionAsset conditionAsset,
        GenerationControl control,
        string idempotencyKey,
        string correlationId,
        int attempt,
        DateTimeOffset createdAt,
        string evidenceBoundary,
        string version)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("A job identifier is required.", nameof(id));
        }
        ArgumentNullException.ThrowIfNull(adapterRegistration);
        ArgumentNullException.ThrowIfNull(conditionAsset);
        ArgumentNullException.ThrowIfNull(control);
        if (string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Trim().Length is < 8 or > 100)
        {
            throw new ArgumentException("Idempotency key must contain between 8 and 100 characters.", nameof(idempotencyKey));
        }
        if (string.IsNullOrWhiteSpace(correlationId) || correlationId.Trim().Length > 160 ||
            string.IsNullOrWhiteSpace(evidenceBoundary) || string.IsNullOrWhiteSpace(version))
        {
            throw new ArgumentException("Correlation, evidence boundary and version are required.");
        }
        ArgumentOutOfRangeException.ThrowIfLessThan(attempt, 1);

        Id = id;
        AdapterRegistrationId = adapterRegistration.Id;
        ConditionAssetId = conditionAsset.Id;
        AdapterRegistration = adapterRegistration;
        ConditionAsset = conditionAsset;
        Control = control;
        IdempotencyKey = idempotencyKey.Trim();
        CorrelationId = correlationId.Trim();
        Attempt = attempt;
        CreatedAt = createdAt.ToUniversalTime();
        EvidenceBoundary = evidenceBoundary.Trim();
        Version = version.Trim();
        Status = GenerationJobStatus.Validated;
    }

    public Guid Id { get; private set; }
    public Guid AdapterRegistrationId { get; private set; }
    public Guid ConditionAssetId { get; private set; }
    public GenerationControl Control { get; private set; } = null!;
    public string IdempotencyKey { get; private set; } = string.Empty;
    public string CorrelationId { get; private set; } = string.Empty;
    public int Attempt { get; private set; }
    public GenerationJobStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public string EvidenceBoundary { get; private set; } = string.Empty;
    public string Version { get; private set; } = string.Empty;
    public AdapterRegistration AdapterRegistration { get; private set; } = null!;
    public ConditionAsset ConditionAsset { get; private set; } = null!;
    public IReadOnlyCollection<GenerationOutput> Outputs => _outputs.AsReadOnly();
    public IReadOnlyCollection<SafetyEvaluation> SafetyEvaluations => _safetyEvaluations.AsReadOnly();

    public void CompleteControlledReplay(
        GenerationOutput output,
        SafetyEvaluation safetyEvaluation,
        DateTimeOffset completedAt)
    {
        if (Status != GenerationJobStatus.Validated) throw new InvalidOperationException("Only a validated job can complete.");
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(safetyEvaluation);
        if (output.GenerationJobId != Id || safetyEvaluation.GenerationJobId != Id)
        {
            throw new InvalidOperationException("Output and safety evidence must belong to this job.");
        }

        _outputs.Add(output);
        _safetyEvaluations.Add(safetyEvaluation);
        Status = GenerationJobStatus.Succeeded;
        CompletedAt = completedAt.ToUniversalTime();
    }

    public void Cancel(DateTimeOffset cancelledAt)
    {
        if (Status != GenerationJobStatus.Validated) throw new InvalidOperationException("A terminal generation job cannot be cancelled.");
        Status = GenerationJobStatus.Cancelled;
        CompletedAt = cancelledAt.ToUniversalTime();
    }
}
