using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Conditioning;
using GenerativeAI.Control.Infrastructure.Conditioning;
using Microsoft.EntityFrameworkCore;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public static class ConditionedGenerationSeeder
{
    public static readonly Guid AdapterId = Guid.Parse("81000000-0000-0000-0000-000000000001");
    private static readonly DateTimeOffset RegisteredAt = new(2026, 8, 11, 18, 0, 0, TimeSpan.Zero);

    public static async Task SeedAsync(ControlDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.AdapterRegistrations.AnyAsync(cancellationToken)) return;

        var adapter = new AdapterRegistration(
            AdapterId,
            "controlled-evidence-replay-v1",
            "Controlled evidence replay",
            "reference-fixture/1.0",
            "conditioned-evidence-policy/1.0",
            "artifacts/manifests/conditioned-generation-reference-v1.json",
            "This adapter selects an immutable, hashed reference plate. It does not execute a diffusion, ControlNet or LoRA model.",
            true);
        var assets = new[]
        {
            Asset(1, "edge-arch", "Architectural edge map", ConditionKind.EdgeMap, "/evidence/conditioned/condition-edge-arch.svg", "e4b468e17cdcca7506738e33b0bb8a120cf423130f7c63a9c1ca2294635985f3"),
            Asset(2, "depth-terrace", "Terraced depth map", ConditionKind.DepthMap, "/evidence/conditioned/condition-depth-terrace.svg", "77393a5a2b13a14603232ba165bdc3977e0985706f19df42df285255d2188778"),
            Asset(3, "pose-orbit", "Orbital pose map", ConditionKind.PoseMap, "/evidence/conditioned/condition-pose-orbit.svg", "c13f3e4c332def6e652b9f6bd4735d5bd8e543cef50478f8e5fc630789827e66")
        };

        dbContext.AdapterRegistrations.Add(adapter);
        dbContext.ConditionAssets.AddRange(assets);
        for (var index = 0; index < assets.Length; index++)
        {
            var job = SeedJob(index + 1, adapter, assets[index]);
            dbContext.GenerationJobs.Add(job);
            dbContext.AuditEntries.Add(new AuditEntry(
                Guid.Parse($"86000000-0000-0000-0000-{index + 1:D12}"),
                "sprint-03-evidence-seed",
                "conditioned-generation.reference-registered",
                nameof(GenerationJob),
                job.Id.ToString(),
                job.CorrelationId,
                RegisteredAt.AddMinutes(index)));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static ConditionAsset Asset(int id, string slug, string label, ConditionKind kind, string uri, string sha256) => new(
        Guid.Parse($"82000000-0000-0000-0000-{id:D12}"),
        slug,
        label,
        kind,
        uri,
        sha256,
        "Repository-authored condition fixture registered for controlled Sprint 3 replay.",
        "1.0",
        960,
        540);

    private static GenerationJob SeedJob(int id, AdapterRegistration adapter, ConditionAsset asset)
    {
        var jobId = Guid.Parse($"83000000-0000-0000-0000-{id:D12}");
        var createdAt = RegisteredAt.AddMinutes(id - 1);
        var prompts = new[]
        {
            "A minimal architectural arch with a warm horizon",
            "A layered abstract landscape with visible depth ordering",
            "An articulated figure contained by orbital guides"
        };
        var job = new GenerationJob(
            jobId,
            adapter,
            asset,
            new GenerationControl(prompts[id - 1], "photorealistic claim, unsupported detail", 2406 + id, 28, 6.5m),
            $"sprint-03-seed-{id:D2}",
            $"sprint-03-reference-{id:D2}",
            1,
            createdAt,
            "Controlled evidence replay only. The registered output was not generated from this prompt.",
            "1.0");
        var selector = new RegisteredEvidenceReplaySelector();
        var selection = selector.SelectRegisteredOutput(asset, job.Control.Seed);
        job.CompleteControlledReplay(
            new GenerationOutput(
                Guid.Parse($"84000000-0000-0000-0000-{id:D12}"),
                jobId,
                1,
                selection.Uri,
                selection.Sha256,
                selection.Caption,
                selection.Provenance,
                OutputEvidenceKind.ControlledReferenceFixture,
                true),
            new SafetyEvaluation(
                Guid.Parse($"85000000-0000-0000-0000-{id:D12}"),
                jobId,
                SafetyEvaluationOutcome.ReviewRequired,
                "conditioned-evidence-policy/1.0",
                "Registered URI and SHA-256 evidence passed the repository allowlist.",
                "No semantic safety or prompt-alignment model was executed.",
                createdAt),
            createdAt);
        return job;
    }
}
