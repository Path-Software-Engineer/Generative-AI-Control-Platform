namespace GenerativeAI.Control.Domain.GanProgress;

public enum GanFailureSeverity
{
    Information = 0,
    Caution = 1,
    High = 2
}

public sealed class GanFailureMode
{
    private GanFailureMode() { }

    public GanFailureMode(
        Guid id,
        Guid trainingRunId,
        string slug,
        string title,
        string signal,
        string evidence,
        string response,
        GanFailureSeverity severity,
        bool illustratedInFixture)
    {
        if (id == Guid.Empty || trainingRunId == Guid.Empty) throw new ArgumentException("Failure mode identifiers are required.");
        if (string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(title)) throw new ArgumentException("A failure mode slug and title are required.");
        if (string.IsNullOrWhiteSpace(signal) || string.IsNullOrWhiteSpace(evidence) || string.IsNullOrWhiteSpace(response))
        {
            throw new ArgumentException("Signal, evidence and response are required.");
        }
        if (!Enum.IsDefined(severity)) throw new ArgumentOutOfRangeException(nameof(severity), "Failure severity must be supported.");

        Id = id;
        TrainingRunId = trainingRunId;
        Slug = slug.Trim().ToLowerInvariant();
        Title = title.Trim();
        Signal = signal.Trim();
        Evidence = evidence.Trim();
        Response = response.Trim();
        Severity = severity;
        IllustratedInFixture = illustratedInFixture;
    }

    public Guid Id { get; private set; }
    public Guid TrainingRunId { get; private set; }
    public GanTrainingRun? TrainingRun { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Signal { get; private set; } = string.Empty;
    public string Evidence { get; private set; } = string.Empty;
    public string Response { get; private set; } = string.Empty;
    public GanFailureSeverity Severity { get; private set; }
    public bool IllustratedInFixture { get; private set; }
}
