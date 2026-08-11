using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Catalog;
using GenerativeAI.Control.Domain.Safety;
using Microsoft.EntityFrameworkCore;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public static class CatalogSeeder
{
    public static readonly Guid VaeFamilyId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid GanFamilyId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid DiffusionFamilyId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    public static readonly Guid VaeNoteId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid GanNoteId = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public static readonly Guid DiffusionNoteId = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private static readonly DateTimeOffset PublishedAt = new(2026, 8, 8, 12, 0, 0, TimeSpan.Zero);

    public static async Task SeedAsync(ControlDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.ModelFamilies.AnyAsync(cancellationToken)) return;

        var families = new[]
        {
            new ModelFamily(VaeFamilyId, "vae", "Variational Autoencoder", "A probabilistic encoder-decoder that learns a structured latent distribution.", "Encode observations into distribution parameters, sample a latent representation and decode it.", "#72d6c9", 1, "1.0", PublishedAt),
            new ModelFamily(GanFamilyId, "gan", "Generative Adversarial Network", "Two networks learn through an adversarial objective: one proposes samples and one evaluates them.", "A generator and discriminator improve through competing losses; neither loss alone proves output quality.", "#ffb86b", 2, "1.0", PublishedAt),
            new ModelFamily(DiffusionFamilyId, "diffusion", "Diffusion Model", "A generative process that learns to reverse controlled corruption over a sequence of denoising steps.", "Noise is added during the forward process; a learned denoiser estimates a reverse path, optionally guided by conditioning.", "#a78bfa", 3, "1.0", PublishedAt)
        };

        var notes = new[]
        {
            new ModelNote(VaeNoteId, VaeFamilyId, "vae-latent-reconstruction", "From observation to a navigable latent space", "The encoder returns distribution parameters instead of a single coordinate. Reparameterized sampling keeps the training path differentiable before the decoder reconstructs an observation.", "A smooth latent space supports interpolation, but nearby coordinates do not guarantee semantic equivalence or production-quality generation.", "1.0", 1, EditorialStatus.Published, PublishedAt),
            new ModelNote(GanNoteId, GanFamilyId, "gan-adversarial-loop", "A proposal-and-critique learning loop", "The generator maps a latent vector to a candidate sample while the discriminator estimates whether observations resemble the reference distribution. Their objectives interact throughout training.", "Loss balance is contextual. A low generator or discriminator loss is not an independent quality score and can hide collapse or instability.", "1.0", 2, EditorialStatus.Published, PublishedAt),
            new ModelNote(DiffusionNoteId, DiffusionFamilyId, "diffusion-denoising-path", "Generation as an iterative denoising path", "A forward process defines progressive corruption. A learned model estimates how to reverse that corruption over multiple steps, with conditioning acting as guidance rather than a guarantee.", "This Sprint 1 note explains the mechanism only. Executable diffusion experiments and scientific evidence remain outside the product boundary until validated artifacts arrive from AI Engineer Project 32.", "1.0", 3, EditorialStatus.Published, PublishedAt)
        };

        var stages = new[]
        {
            Stage(1, VaeNoteId, 1, "Observation", "A sample enters the encoder."),
            Stage(2, VaeNoteId, 2, "Distribution", "The encoder estimates mean and scale for a latent distribution."),
            Stage(3, VaeNoteId, 3, "Sample", "Reparameterization produces a latent point while preserving gradients."),
            Stage(4, VaeNoteId, 4, "Decode", "The decoder maps the latent representation back to observation space."),
            Stage(5, GanNoteId, 1, "Latent input", "A controlled random vector seeds a candidate."),
            Stage(6, GanNoteId, 2, "Generator", "The generator transforms the vector into a proposed sample."),
            Stage(7, GanNoteId, 3, "Discriminator", "The discriminator evaluates reference and generated observations."),
            Stage(8, GanNoteId, 4, "Adversarial update", "Separate objectives update each network without creating a single quality certificate."),
            Stage(9, DiffusionNoteId, 1, "Reference sample", "The forward process begins from an observation during training."),
            Stage(10, DiffusionNoteId, 2, "Add noise", "A schedule progressively corrupts the sample."),
            Stage(11, DiffusionNoteId, 3, "Estimate noise", "A network predicts a denoising direction for the current step."),
            Stage(12, DiffusionNoteId, 4, "Reverse path", "Repeated denoising produces a candidate, optionally guided by a condition.")
        };

        var artifacts = new[]
        {
            new ArtifactReference(Guid.Parse("40000000-0000-0000-0000-000000000001"), VaeNoteId, "VAE visual note manifest", "artifacts/manifests/vae-visual-note-v1.json", "994aaef22dddd48fd39215dec63ce04ec3fc52dcbb3e124e33407c088983f9eb", "Repository-controlled Sprint 1 manifest."),
            new ArtifactReference(Guid.Parse("40000000-0000-0000-0000-000000000002"), GanNoteId, "GAN visual note manifest", "artifacts/manifests/gan-visual-note-v1.json", "d5149ce8609adc81f66d7ce248dac236116a92c523098fdaeec72ad6a3ac3034", "Repository-controlled Sprint 1 manifest."),
            new ArtifactReference(Guid.Parse("40000000-0000-0000-0000-000000000003"), DiffusionNoteId, "Diffusion visual note manifest", "artifacts/manifests/diffusion-visual-note-v1.json", "4b488fb278dcee37d9f97bcdabeccfbe6f52de4611eeef017d0ac547a78ffaa2", "Repository-controlled Sprint 1 manifest; executable evidence is deferred.")
        };

        var safetyNotes = new[]
        {
            Safety(1, "metrics-are-contextual", "Metrics require context", "A single loss or similarity value can be mistaken for a complete quality judgment.", "Show the metric definition, evidence source and interpretation boundary together.", "Human evaluation and external validation may still be required.", SafetySeverity.High),
            Safety(2, "conditioning-is-not-obedience", "Conditioning is guidance, not obedience", "A conditioned model can ignore, partially follow or distort the requested condition.", "Preserve the condition, output provenance and explicit alignment evidence.", "No control parameter guarantees semantic compliance.", SafetySeverity.High),
            Safety(3, "training-data-effects", "Training data shapes outputs", "Biases, exclusions and unsafe patterns in source data can surface in generated outputs.", "Record model provenance and evaluate outputs against a documented policy.", "A safety note is not a guarantee that a model or output is safe.", SafetySeverity.Caution),
            Safety(4, "conceptual-evidence-only", "Conceptual evidence is not a model run", "A diagram can be read as proof that an execution occurred.", "Label every Sprint 1 artifact as an editorial visual note and expose no run controls.", "Runtime behavior remains unverified until later sprints integrate controlled workers.", SafetySeverity.Information)
        };

        dbContext.ModelFamilies.AddRange(families);
        dbContext.ModelNotes.AddRange(notes);
        dbContext.ModelNoteStages.AddRange(stages);
        dbContext.ArtifactReferences.AddRange(artifacts);
        dbContext.SafetyNotes.AddRange(safetyNotes);
        dbContext.AuditEntries.AddRange(notes.Select((note, index) => new AuditEntry(
            Guid.Parse($"60000000-0000-0000-0000-{index + 1:D12}"),
            "sprint-01-editorial-seed",
            "model-note.published",
            nameof(ModelNote),
            note.Id.ToString(),
            "sprint-01-seed-v1",
            PublishedAt)));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static ModelNoteStage Stage(int id, Guid noteId, int position, string label, string description) =>
        new(Guid.Parse($"30000000-0000-0000-0000-{id:D12}"), noteId, position, label, description);

    private static SafetyNote Safety(int id, string slug, string title, string risk, string control, string limitation, SafetySeverity severity) =>
        new(Guid.Parse($"50000000-0000-0000-0000-{id:D12}"), slug, title, risk, control, limitation, severity, "1.0");
}
