using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Catalog;
using GenerativeAI.Control.Domain.GanProgress;
using GenerativeAI.Control.Domain.Safety;
using Microsoft.EntityFrameworkCore;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public sealed class ControlDbContext(DbContextOptions<ControlDbContext> options) : DbContext(options)
{
    public DbSet<ModelFamily> ModelFamilies => Set<ModelFamily>();
    public DbSet<ModelNote> ModelNotes => Set<ModelNote>();
    public DbSet<ModelNoteStage> ModelNoteStages => Set<ModelNoteStage>();
    public DbSet<ArtifactReference> ArtifactReferences => Set<ArtifactReference>();
    public DbSet<SafetyNote> SafetyNotes => Set<SafetyNote>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<GanConceptCard> GanConceptCards => Set<GanConceptCard>();
    public DbSet<GanTrainingRun> GanTrainingRuns => Set<GanTrainingRun>();
    public DbSet<GanLossObservation> GanLossObservations => Set<GanLossObservation>();
    public DbSet<GanEpochSnapshot> GanEpochSnapshots => Set<GanEpochSnapshot>();
    public DbSet<GanFailureMode> GanFailureModes => Set<GanFailureMode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ControlDbContext).Assembly);
    }
}
