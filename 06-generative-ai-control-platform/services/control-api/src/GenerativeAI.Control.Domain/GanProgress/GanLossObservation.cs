namespace GenerativeAI.Control.Domain.GanProgress;

public sealed class GanLossObservation
{
    private GanLossObservation() { }

    public GanLossObservation(
        Guid id,
        Guid trainingRunId,
        int epoch,
        decimal generatorLoss,
        decimal discriminatorLoss,
        string interpretation)
    {
        if (id == Guid.Empty || trainingRunId == Guid.Empty) throw new ArgumentException("Loss observation identifiers are required.");
        ArgumentOutOfRangeException.ThrowIfLessThan(epoch, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(generatorLoss);
        ArgumentOutOfRangeException.ThrowIfNegative(discriminatorLoss);
        if (string.IsNullOrWhiteSpace(interpretation)) throw new ArgumentException("A contextual interpretation is required.", nameof(interpretation));

        Id = id;
        TrainingRunId = trainingRunId;
        Epoch = epoch;
        GeneratorLoss = generatorLoss;
        DiscriminatorLoss = discriminatorLoss;
        Interpretation = interpretation.Trim();
    }

    public Guid Id { get; private set; }
    public Guid TrainingRunId { get; private set; }
    public GanTrainingRun? TrainingRun { get; private set; }
    public int Epoch { get; private set; }
    public decimal GeneratorLoss { get; private set; }
    public decimal DiscriminatorLoss { get; private set; }
    public string Interpretation { get; private set; } = string.Empty;
}
