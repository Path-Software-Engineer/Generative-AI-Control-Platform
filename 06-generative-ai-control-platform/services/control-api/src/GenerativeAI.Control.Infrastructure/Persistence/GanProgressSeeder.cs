using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.GanProgress;
using Microsoft.EntityFrameworkCore;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public static class GanProgressSeeder
{
    public static readonly Guid ReferenceRunId = Guid.Parse("71000000-0000-0000-0000-000000000001");
    private static readonly DateTimeOffset RegisteredAt = new(2026, 8, 10, 12, 0, 0, TimeSpan.Zero);

    public static async Task SeedAsync(ControlDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.GanTrainingRuns.AnyAsync(cancellationToken)) return;

        var concepts = new[]
        {
            Concept(1, "generator", "Proposal network", "Generator", "Maps a latent vector into a candidate sample.", "Improve candidates using gradients received through the discriminator.", "A generator loss is an optimization signal, not a standalone image-quality score.", 1),
            Concept(2, "discriminator", "Critique network", "Discriminator", "Separates reference observations from generated candidates.", "Learn a decision boundary while exposing a useful learning signal to the generator.", "High discriminator confidence can coexist with stalled generator learning.", 2),
            Concept(3, "adversarial-loop", "Coupled optimization", "Adversarial loop", "Alternates two objectives whose balance changes throughout training.", "Preserve comparable checkpoints, losses and samples so the trajectory can be reviewed together.", "Neither convergence nor quality can be inferred from one curve in isolation.", 3)
        };

        var run = new GanTrainingRun(
            ReferenceRunId,
            "gan-geometric-reference-v1",
            "Geometric modes reference progression",
            "Repository-controlled geometric reference fixture",
            "Conceptual two-player GAN trajectory; 64-dimensional latent input",
            64,
            30,
            GanRunStatus.Reviewed,
            GanEvidenceKind.ControlledReferenceFixture,
            "docs/evidence/gan-progress-reference-fixture.md",
            "All losses and sample plates are deterministic pedagogical evidence authored for the software workflow. They are not measurements from a PyTorch training run and must not be used to claim model convergence or visual quality.",
            "1.0",
            RegisteredAt);

        var losses = new[]
        {
            Loss(1, 1, 1.4200m, 0.5800m, "The fixture begins with a weak proposal signal and a comparatively confident critic."),
            Loss(2, 5, 1.1800m, 0.6600m, "Coarse structure appears while both objectives remain intentionally separated."),
            Loss(3, 10, 0.9600m, 0.7900m, "The curves move closer; this does not certify sample diversity."),
            Loss(4, 15, 0.8800m, 0.7600m, "A review checkpoint illustrates repeated and distinct modes side by side."),
            Loss(5, 20, 0.8100m, 0.7300m, "The trajectory stabilizes within the fixture, but stability is not production validation."),
            Loss(6, 25, 0.7800m, 0.7500m, "Loss movement is small enough to prioritize qualitative sample review."),
            Loss(7, 30, 0.7600m, 0.7400m, "The reviewed checkpoint closes the teaching sequence without a convergence claim.")
        };

        var snapshots = new[]
        {
            Snapshot(1, 1, "/evidence/gan/epoch-001.svg", "19b3725eb305990338427c68442607f154312c1687b1b2a0f440cccaa9552a3a", "Noise-dominant reference plate", "Shapes are fragmented and do not yet form consistent modes."),
            Snapshot(2, 5, "/evidence/gan/epoch-005.svg", "324e11d845804d64d740641110baefd9b68e87ed78abb8bb42892dc2e71868aa", "Coarse-structure reference plate", "Several coarse modes appear, with visible imbalance in scale and placement."),
            Snapshot(3, 15, "/evidence/gan/epoch-015.svg", "f5a59852e37de65b4ce0f6ed6e7d7d5ac4c7c2517cabaa244dcf51a3da4154c8", "Diversity-review reference plate", "Repeated and distinct geometric families make collapse inspection explicit."),
            Snapshot(4, 30, "/evidence/gan/epoch-030.svg", "8ef3fe651def3ad391c606c2af40538a841b29311226ab900ff092c46491c6e5", "Reviewed-checkpoint reference plate", "The fixture closes with varied geometric modes; this is an illustration, not generated evidence.")
        };

        var failures = new[]
        {
            Failure(1, "mode-collapse", "Mode collapse", "Many latent inputs map to nearly identical outputs.", "The epoch 15 reference plate includes repeated shape families to make the review question visible.", "Compare checkpoints and inspect variety before accepting a run; losses alone are insufficient.", GanFailureSeverity.High, true),
            Failure(2, "critic-dominance", "Discriminator dominance", "The critic becomes confident while generator updates stop producing useful changes.", "The fixture documents the signal but does not claim that a measured critic dominated a real run.", "Review learning rates, update ratios and gradients in the originating experiment.", GanFailureSeverity.High, false),
            Failure(3, "oscillating-losses", "Oscillating objectives", "Generator and discriminator losses alternate without a stable qualitative trajectory.", "Small fixture movements demonstrate why curves must be read with the sample gallery.", "Use consistent checkpoints and investigate objective balance instead of targeting a single loss value.", GanFailureSeverity.Caution, true),
            Failure(4, "loss-quality-mismatch", "Loss-quality mismatch", "Loss values improve while samples remain repetitive, implausible or low quality.", "The platform deliberately separates numeric observations from qualitative snapshot notes.", "Require sample review and external metrics before any readiness decision.", GanFailureSeverity.High, true)
        };

        foreach (var loss in losses) run.RegisterLossObservation(loss);
        foreach (var snapshot in snapshots) run.RegisterSnapshot(snapshot);
        foreach (var failure in failures) run.RegisterFailureMode(failure);

        dbContext.GanConceptCards.AddRange(concepts);
        dbContext.GanTrainingRuns.Add(run);
        dbContext.AuditEntries.Add(new AuditEntry(
            Guid.Parse("76000000-0000-0000-0000-000000000001"),
            "sprint-02-evidence-seed",
            "gan-progress.reference-registered",
            nameof(GanTrainingRun),
            run.Id.ToString(),
            "sprint-02-seed-v1",
            RegisteredAt));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static GanConceptCard Concept(int id, string slug, string role, string title, string description, string responsibility, string boundary, int order) =>
        new(Guid.Parse($"70000000-0000-0000-0000-{id:D12}"), slug, role, title, description, responsibility, boundary, order, "1.0");

    private static GanLossObservation Loss(int id, int epoch, decimal generatorLoss, decimal discriminatorLoss, string interpretation) =>
        new(Guid.Parse($"72000000-0000-0000-0000-{id:D12}"), ReferenceRunId, epoch, generatorLoss, discriminatorLoss, interpretation);

    private static GanEpochSnapshot Snapshot(int id, int epoch, string uri, string sha256, string caption, string diversityNote) =>
        new(Guid.Parse($"73000000-0000-0000-0000-{id:D12}"), ReferenceRunId, epoch, uri, sha256, caption, diversityNote, true);

    private static GanFailureMode Failure(int id, string slug, string title, string signal, string evidence, string response, GanFailureSeverity severity, bool illustrated) =>
        new(Guid.Parse($"74000000-0000-0000-0000-{id:D12}"), ReferenceRunId, slug, title, signal, evidence, response, severity, illustrated);
}
