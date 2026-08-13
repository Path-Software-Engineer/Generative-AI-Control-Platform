using System;
using GenerativeAI.Control.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#pragma warning disable CA1861 // EF Core migrations use inline composite-index arrays.

#nullable disable

namespace GenerativeAI.Control.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ControlDbContext))]
    [Migration("20260811190000_AddConditionedGenerationControlPanel")]
    public partial class AddConditionedGenerationControlPanel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "adapter_registrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Name = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    ExecutionMode = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    ModelVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    PolicyVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    SourceReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    EvidenceBoundary = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_adapter_registrations", x => x.Id));

            migrationBuilder.CreateTable(
                name: "condition_assets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Label = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Uri = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Sha256 = table.Column<string>(type: "character(64)", maxLength: 64, nullable: false),
                    Provenance = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Width = table.Column<int>(type: "integer", nullable: false),
                    Height = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_condition_assets", x => x.Id));

            migrationBuilder.CreateTable(
                name: "generation_jobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AdapterRegistrationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConditionAssetId = table.Column<Guid>(type: "uuid", nullable: false),
                    Prompt = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    NegativePrompt = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    Seed = table.Column<long>(type: "bigint", nullable: false),
                    Steps = table.Column<int>(type: "integer", nullable: false),
                    GuidanceScale = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CorrelationId = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Attempt = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    EvidenceBoundary = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: false),
                    Version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_generation_jobs", x => x.Id);
                    table.ForeignKey("FK_generation_jobs_adapter_registrations_AdapterRegistrationId", x => x.AdapterRegistrationId, "adapter_registrations", "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_generation_jobs_condition_assets_ConditionAssetId", x => x.ConditionAssetId, "condition_assets", "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "generation_outputs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GenerationJobId = table.Column<Guid>(type: "uuid", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    Uri = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Sha256 = table.Column<string>(type: "character(64)", maxLength: 64, nullable: false),
                    Caption = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Provenance = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: false),
                    EvidenceKind = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    IsReferenceOnly = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_generation_outputs", x => x.Id);
                    table.ForeignKey("FK_generation_outputs_generation_jobs_GenerationJobId", x => x.GenerationJobId, "generation_jobs", "Id", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "safety_evaluations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GenerationJobId = table.Column<Guid>(type: "uuid", nullable: false),
                    Outcome = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    CriteriaVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Finding = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Limitation = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    EvaluatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_safety_evaluations", x => x.Id);
                    table.ForeignKey("FK_safety_evaluations_generation_jobs_GenerationJobId", x => x.GenerationJobId, "generation_jobs", "Id", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex("IX_adapter_registrations_Slug", "adapter_registrations", "Slug", unique: true);
            migrationBuilder.CreateIndex("IX_condition_assets_Slug", "condition_assets", "Slug", unique: true);
            migrationBuilder.CreateIndex("IX_generation_jobs_AdapterRegistrationId", "generation_jobs", "AdapterRegistrationId");
            migrationBuilder.CreateIndex("IX_generation_jobs_ConditionAssetId", "generation_jobs", "ConditionAssetId");
            migrationBuilder.CreateIndex("IX_generation_jobs_CorrelationId", "generation_jobs", "CorrelationId");
            migrationBuilder.CreateIndex("IX_generation_jobs_IdempotencyKey", "generation_jobs", "IdempotencyKey", unique: true);
            migrationBuilder.CreateIndex("IX_generation_outputs_GenerationJobId_Position", "generation_outputs", new[] { "GenerationJobId", "Position" }, unique: true);
            migrationBuilder.CreateIndex("IX_safety_evaluations_GenerationJobId_CriteriaVersion", "safety_evaluations", new[] { "GenerationJobId", "CriteriaVersion" }, unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("generation_outputs");
            migrationBuilder.DropTable("safety_evaluations");
            migrationBuilder.DropTable("generation_jobs");
            migrationBuilder.DropTable("adapter_registrations");
            migrationBuilder.DropTable("condition_assets");
        }
    }
}

#pragma warning restore CA1861
