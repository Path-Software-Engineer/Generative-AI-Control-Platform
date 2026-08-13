using GenerativeAI.Control.Domain.Conditioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenerativeAI.Control.Infrastructure.Persistence;

internal sealed class AdapterRegistrationConfiguration : IEntityTypeConfiguration<AdapterRegistration>
{
    public void Configure(EntityTypeBuilder<AdapterRegistration> builder)
    {
        builder.ToTable("adapter_registrations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(180).IsRequired();
        builder.Property(x => x.ExecutionMode).HasConversion<string>().HasMaxLength(48).IsRequired();
        builder.Property(x => x.ModelVersion).HasMaxLength(64).IsRequired();
        builder.Property(x => x.PolicyVersion).HasMaxLength(64).IsRequired();
        builder.Property(x => x.SourceReference).HasMaxLength(500).IsRequired();
        builder.Property(x => x.EvidenceBoundary).HasMaxLength(1200).IsRequired();
    }
}

internal sealed class ConditionAssetConfiguration : IEntityTypeConfiguration<ConditionAsset>
{
    public void Configure(EntityTypeBuilder<ConditionAsset> builder)
    {
        builder.ToTable("condition_assets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Label).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Kind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.Uri).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength().IsRequired();
        builder.Property(x => x.Provenance).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(32).IsRequired();
    }
}

internal sealed class GenerationJobConfiguration : IEntityTypeConfiguration<GenerationJob>
{
    public void Configure(EntityTypeBuilder<GenerationJob> builder)
    {
        builder.ToTable("generation_jobs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IdempotencyKey).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.IdempotencyKey).IsUnique();
        builder.Property(x => x.CorrelationId).HasMaxLength(160).IsRequired();
        builder.HasIndex(x => x.CorrelationId);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.EvidenceBoundary).HasMaxLength(1200).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(32).IsRequired();
        builder.OwnsOne(x => x.Control, control =>
        {
            control.Property(x => x.Prompt).HasColumnName("Prompt").HasMaxLength(400).IsRequired();
            control.Property(x => x.NegativePrompt).HasColumnName("NegativePrompt").HasMaxLength(400).IsRequired();
            control.Property(x => x.Seed).HasColumnName("Seed").IsRequired();
            control.Property(x => x.Steps).HasColumnName("Steps").IsRequired();
            control.Property(x => x.GuidanceScale).HasColumnName("GuidanceScale").HasPrecision(5, 2).IsRequired();
        });
        builder.HasOne(x => x.AdapterRegistration).WithMany().HasForeignKey(x => x.AdapterRegistrationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ConditionAsset).WithMany().HasForeignKey(x => x.ConditionAssetId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Outputs).WithOne(x => x.GenerationJob).HasForeignKey(x => x.GenerationJobId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.SafetyEvaluations).WithOne(x => x.GenerationJob).HasForeignKey(x => x.GenerationJobId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class GenerationOutputConfiguration : IEntityTypeConfiguration<GenerationOutput>
{
    public void Configure(EntityTypeBuilder<GenerationOutput> builder)
    {
        builder.ToTable("generation_outputs");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.GenerationJobId, x.Position }).IsUnique();
        builder.Property(x => x.Uri).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength().IsRequired();
        builder.Property(x => x.Caption).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Provenance).HasMaxLength(1200).IsRequired();
        builder.Property(x => x.EvidenceKind).HasConversion<string>().HasMaxLength(48).IsRequired();
    }
}

internal sealed class SafetyEvaluationConfiguration : IEntityTypeConfiguration<SafetyEvaluation>
{
    public void Configure(EntityTypeBuilder<SafetyEvaluation> builder)
    {
        builder.ToTable("safety_evaluations");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.GenerationJobId, x.CriteriaVersion }).IsUnique();
        builder.Property(x => x.Outcome).HasConversion<string>().HasMaxLength(48).IsRequired();
        builder.Property(x => x.CriteriaVersion).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Finding).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Limitation).HasMaxLength(1000).IsRequired();
    }
}
