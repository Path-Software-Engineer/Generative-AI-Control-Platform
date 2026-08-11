using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Catalog;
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ControlDbContext).Assembly);
    }
}
