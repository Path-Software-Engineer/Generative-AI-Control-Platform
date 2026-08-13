using GenerativeAI.Control.Domain.GanProgress;

namespace GenerativeAI.Control.Domain.Tests;

public sealed class GanTrainingRunTests
{
    [Fact]
    public void RunRequiresPositiveTrainingDimensions()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateRun(latentDimensions: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateRun(totalEpochs: 0));
    }

    [Fact]
    public void LossObservationRequiresContextAndNonNegativeValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GanLossObservation(
            Guid.NewGuid(), Guid.NewGuid(), 1, -0.1m, 0.5m, "Context"));
        Assert.Throws<ArgumentException>(() => new GanLossObservation(
            Guid.NewGuid(), Guid.NewGuid(), 1, 0.8m, 0.5m, " "));
    }

    [Fact]
    public void SnapshotRequiresAnImmutableSha256Reference()
    {
        Assert.Throws<ArgumentException>(() => new GanEpochSnapshot(
            Guid.NewGuid(), Guid.NewGuid(), 5, "/evidence/gan/sample.svg", "invalid", "Caption", "Diversity note", true));

        var snapshot = new GanEpochSnapshot(
            Guid.NewGuid(), Guid.NewGuid(), 5, "/evidence/gan/sample.svg", new string('a', 64), "Caption", "Diversity note", true);

        Assert.True(snapshot.IsReferenceOnly);
        Assert.Equal(5, snapshot.Epoch);
    }

    [Theory]
    [InlineData("https://example.com/sample.svg")]
    [InlineData("/evidence/gan/../sample.svg")]
    [InlineData("/evidence/gan/sample.png")]
    [InlineData("//example.com/evidence/gan/sample.svg")]
    public void SnapshotRejectsUrisOutsideTheEvidenceAllowlist(string sampleUri)
    {
        Assert.Throws<ArgumentException>(() => new GanEpochSnapshot(
            Guid.NewGuid(), Guid.NewGuid(), 5, sampleUri, new string('a', 64), "Caption", "Diversity note", true));
    }

    [Fact]
    public void RunRejectsEvidenceFromAnotherRunOrBeyondItsHorizon()
    {
        var run = CreateRun(totalEpochs: 10);

        Assert.Throws<InvalidOperationException>(() => run.RegisterLossObservation(new GanLossObservation(
            Guid.NewGuid(), Guid.NewGuid(), 5, 0.8m, 0.7m, "Foreign run")));
        Assert.Throws<InvalidOperationException>(() => run.RegisterSnapshot(new GanEpochSnapshot(
            Guid.NewGuid(), run.Id, 11, "/evidence/gan/sample.svg", new string('a', 64), "Caption", "Diversity", true)));
    }

    private static GanTrainingRun CreateRun(int latentDimensions = 64, int totalEpochs = 30) => new(
        Guid.NewGuid(),
        "reference-run",
        "Reference run",
        "Controlled fixture",
        "Conceptual architecture",
        latentDimensions,
        totalEpochs,
        GanRunStatus.Reviewed,
        GanEvidenceKind.ControlledReferenceFixture,
        "docs/evidence.md",
        "Not a model run.",
        "1.0",
        DateTimeOffset.UtcNow);
}
