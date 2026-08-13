using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Catalog;
using GenerativeAI.Control.Domain.Safety;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenerativeAI.Control.Infrastructure.Persistence;

internal sealed class ModelFamilyConfiguration : IEntityTypeConfiguration<ModelFamily>
{
    public void Configure(EntityTypeBuilder<ModelFamily> builder)
    {
        builder.ToTable("model_families");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Summary).HasMaxLength(800).IsRequired();
        builder.Property(x => x.CoreMechanism).HasMaxLength(400).IsRequired();
        builder.Property(x => x.Accent).HasMaxLength(16).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(32).IsRequired();
        builder.HasMany(x => x.Notes).WithOne(x => x.Family).HasForeignKey(x => x.FamilyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ModelNoteConfiguration : IEntityTypeConfiguration<ModelNote>
{
    public void Configure(EntityTypeBuilder<ModelNote> builder)
    {
        builder.ToTable("model_notes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(96).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Title).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Summary).HasMaxLength(1200).IsRequired();
        builder.Property(x => x.InterpretationBoundary).HasMaxLength(800).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasMany(x => x.Stages).WithOne(x => x.ModelNote).HasForeignKey(x => x.ModelNoteId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Artifacts).WithOne(x => x.ModelNote).HasForeignKey(x => x.ModelNoteId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ModelNoteStageConfiguration : IEntityTypeConfiguration<ModelNoteStage>
{
    public void Configure(EntityTypeBuilder<ModelNoteStage> builder)
    {
        builder.ToTable("model_note_stages");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.ModelNoteId, x.Position }).IsUnique();
        builder.Property(x => x.Label).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(800).IsRequired();
    }
}

internal sealed class ArtifactReferenceConfiguration : IEntityTypeConfiguration<ArtifactReference>
{
    public void Configure(EntityTypeBuilder<ArtifactReference> builder)
    {
        builder.ToTable("artifact_references");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Label).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Uri).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength().IsRequired();
        builder.Property(x => x.Provenance).HasMaxLength(800).IsRequired();
    }
}

internal sealed class SafetyNoteConfiguration : IEntityTypeConfiguration<SafetyNote>
{
    public void Configure(EntityTypeBuilder<SafetyNote> builder)
    {
        builder.ToTable("safety_notes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(96).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Title).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Risk).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Control).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Limitation).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Severity).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(32).IsRequired();
    }
}

internal sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("audit_entries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Actor).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Action).HasMaxLength(120).IsRequired();
        builder.Property(x => x.ResourceType).HasMaxLength(120).IsRequired();
        builder.Property(x => x.ResourceId).HasMaxLength(160).IsRequired();
        builder.Property(x => x.CorrelationId).HasMaxLength(160).IsRequired();
        builder.HasIndex(x => x.CorrelationId);
    }
}
