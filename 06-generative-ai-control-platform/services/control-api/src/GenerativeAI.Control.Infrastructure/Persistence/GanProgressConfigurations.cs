using GenerativeAI.Control.Domain.GanProgress;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenerativeAI.Control.Infrastructure.Persistence;

internal sealed class GanConceptCardConfiguration : IEntityTypeConfiguration<GanConceptCard>
{
    public void Configure(EntityTypeBuilder<GanConceptCard> builder)
    {
        builder.ToTable("gan_concept_cards");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(96).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Role).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.TrainingResponsibility).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.InterpretationBoundary).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(32).IsRequired();
    }
}

internal sealed class GanTrainingRunConfiguration : IEntityTypeConfiguration<GanTrainingRun>
{
    public void Configure(EntityTypeBuilder<GanTrainingRun> builder)
    {
        builder.ToTable("gan_training_runs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Dataset).HasMaxLength(240).IsRequired();
        builder.Property(x => x.Architecture).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.EvidenceKind).HasConversion<string>().HasMaxLength(48).IsRequired();
        builder.Property(x => x.SourceReference).HasMaxLength(500).IsRequired();
        builder.Property(x => x.EvidenceBoundary).HasMaxLength(1200).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(32).IsRequired();
        builder.HasMany(x => x.LossObservations).WithOne(x => x.TrainingRun).HasForeignKey(x => x.TrainingRunId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Snapshots).WithOne(x => x.TrainingRun).HasForeignKey(x => x.TrainingRunId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.FailureModes).WithOne(x => x.TrainingRun).HasForeignKey(x => x.TrainingRunId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class GanLossObservationConfiguration : IEntityTypeConfiguration<GanLossObservation>
{
    public void Configure(EntityTypeBuilder<GanLossObservation> builder)
    {
        builder.ToTable("gan_loss_observations");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.TrainingRunId, x.Epoch }).IsUnique();
        builder.Property(x => x.GeneratorLoss).HasPrecision(8, 4);
        builder.Property(x => x.DiscriminatorLoss).HasPrecision(8, 4);
        builder.Property(x => x.Interpretation).HasMaxLength(800).IsRequired();
    }
}

internal sealed class GanEpochSnapshotConfiguration : IEntityTypeConfiguration<GanEpochSnapshot>
{
    public void Configure(EntityTypeBuilder<GanEpochSnapshot> builder)
    {
        builder.ToTable("gan_epoch_snapshots");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.TrainingRunId, x.Epoch }).IsUnique();
        builder.Property(x => x.SampleUri).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength().IsRequired();
        builder.Property(x => x.Caption).HasMaxLength(500).IsRequired();
        builder.Property(x => x.DiversityNote).HasMaxLength(800).IsRequired();
    }
}

internal sealed class GanFailureModeConfiguration : IEntityTypeConfiguration<GanFailureMode>
{
    public void Configure(EntityTypeBuilder<GanFailureMode> builder)
    {
        builder.ToTable("gan_failure_modes");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.TrainingRunId, x.Slug }).IsUnique();
        builder.Property(x => x.Slug).HasMaxLength(96).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Signal).HasMaxLength(800).IsRequired();
        builder.Property(x => x.Evidence).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Response).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Severity).HasConversion<string>().HasMaxLength(32).IsRequired();
    }
}
