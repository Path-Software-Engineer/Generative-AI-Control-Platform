using GenerativeAI.Control.Domain.Conditioning;

namespace GenerativeAI.Control.Domain.Tests;

public sealed class ConditionedGenerationTests
{
    [Fact]
    public void ControlRejectsValuesOutsideTheGovernedRanges()
    {
        Assert.Throws<ArgumentException>(() => new GenerationControl("x", string.Empty, 1, 20, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GenerationControl("valid prompt", string.Empty, -1, 20, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GenerationControl("valid prompt", string.Empty, 1, 51, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GenerationControl("valid prompt", string.Empty, 1, 20, 21));
    }

    [Theory]
    [InlineData("https://example.com/condition.svg")]
    [InlineData("/evidence/conditioned/../condition.svg")]
    [InlineData("/evidence/conditioned/condition.png")]
    public void ConditionAssetRejectsUrisOutsideTheLocalAllowlist(string uri)
    {
        Assert.Throws<ArgumentException>(() => new ConditionAsset(
            Guid.NewGuid(), "asset", "Asset", ConditionKind.EdgeMap, uri, new string('a', 64),
            "Repository fixture", "1.0", 960, 540));
    }

    [Fact]
    public void ValidatedJobCompletesWithOwnedReferenceAndSafetyEvidence()
    {
        var adapter = CreateAdapter();
        var asset = CreateAsset();
        var job = new GenerationJob(
            Guid.NewGuid(), adapter, asset, new GenerationControl("valid prompt", string.Empty, 7, 20, 5),
            "idempotency-key", "correlation", 1, DateTimeOffset.UtcNow, "No inference occurred.", "1.0");

        job.CompleteControlledReplay(
            new GenerationOutput(Guid.NewGuid(), job.Id, 1, "/evidence/conditioned/output-edge-arch.svg",
                new string('b', 64), "Reference", "Repository fixture",
                OutputEvidenceKind.ControlledReferenceFixture, true),
            new SafetyEvaluation(Guid.NewGuid(), job.Id, SafetyEvaluationOutcome.ReviewRequired,
                "policy/1.0", "Allowlist passed.", "No semantic evaluator ran.", DateTimeOffset.UtcNow),
            DateTimeOffset.UtcNow);

        Assert.Equal(GenerationJobStatus.Succeeded, job.Status);
        Assert.True(Assert.Single(job.Outputs).IsReferenceOnly);
        Assert.Equal(SafetyEvaluationOutcome.ReviewRequired, Assert.Single(job.SafetyEvaluations).Outcome);
    }

    private static AdapterRegistration CreateAdapter() => new(
        Guid.NewGuid(), "controlled-evidence-replay-v1", "Controlled evidence replay",
        "reference-fixture/1.0", "policy/1.0", "manifest.json", "No inference occurred.", true);

    private static ConditionAsset CreateAsset() => new(
        Guid.NewGuid(), "edge-arch", "Edge arch", ConditionKind.EdgeMap,
        "/evidence/conditioned/condition-edge-arch.svg", new string('a', 64),
        "Repository fixture", "1.0", 960, 540);
}
