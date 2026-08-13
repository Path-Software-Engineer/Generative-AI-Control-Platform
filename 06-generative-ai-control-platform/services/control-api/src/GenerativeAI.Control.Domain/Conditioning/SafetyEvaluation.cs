namespace GenerativeAI.Control.Domain.Conditioning;

public enum SafetyEvaluationOutcome
{
    ReviewRequired = 0,
    AcceptedForControlledEvidence = 1,
    Rejected = 2
}

public sealed class SafetyEvaluation
{
    private SafetyEvaluation() { }

    public SafetyEvaluation(
        Guid id,
        Guid generationJobId,
        SafetyEvaluationOutcome outcome,
        string criteriaVersion,
        string finding,
        string limitation,
        DateTimeOffset evaluatedAt)
    {
        if (id == Guid.Empty || generationJobId == Guid.Empty) throw new ArgumentException("Evaluation and job identifiers are required.");
        if (!Enum.IsDefined(outcome)) throw new ArgumentOutOfRangeException(nameof(outcome));
        if (string.IsNullOrWhiteSpace(criteriaVersion) || string.IsNullOrWhiteSpace(finding) || string.IsNullOrWhiteSpace(limitation))
        {
            throw new ArgumentException("Safety criteria, finding and limitation are required.");
        }

        Id = id;
        GenerationJobId = generationJobId;
        Outcome = outcome;
        CriteriaVersion = criteriaVersion.Trim();
        Finding = finding.Trim();
        Limitation = limitation.Trim();
        EvaluatedAt = evaluatedAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }
    public Guid GenerationJobId { get; private set; }
    public SafetyEvaluationOutcome Outcome { get; private set; }
    public string CriteriaVersion { get; private set; } = string.Empty;
    public string Finding { get; private set; } = string.Empty;
    public string Limitation { get; private set; } = string.Empty;
    public DateTimeOffset EvaluatedAt { get; private set; }
    public GenerationJob GenerationJob { get; private set; } = null!;
}
