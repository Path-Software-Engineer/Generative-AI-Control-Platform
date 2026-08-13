using System;
using GenerativeAI.Control.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#pragma warning disable CA1861 // EF Core migrations use inline composite-index arrays.

#nullable disable

namespace GenerativeAI.Control.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ControlDbContext))]
    [Migration("20260811130000_AddGanProgressBoard")]
    public partial class AddGanProgressBoard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "gan_concept_cards",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: false),
                    Role = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    TrainingResponsibility = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    InterpretationBoundary = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    Version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_gan_concept_cards", x => x.Id));

            migrationBuilder.CreateTable(
                name: "gan_training_runs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Name = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Dataset = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    Architecture = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    LatentDimensions = table.Column<int>(type: "integer", nullable: false),
                    TotalEpochs = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    EvidenceKind = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    SourceReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    EvidenceBoundary = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: false),
                    Version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    RegisteredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_gan_training_runs", x => x.Id));

            migrationBuilder.CreateTable(
                name: "gan_epoch_snapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TrainingRunId = table.Column<Guid>(type: "uuid", nullable: false),
                    Epoch = table.Column<int>(type: "integer", nullable: false),
                    SampleUri = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Sha256 = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: false),
                    Caption = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    DiversityNote = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false),
                    IsReferenceOnly = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gan_epoch_snapshots", x => x.Id);
                    table.ForeignKey("FK_gan_epoch_snapshots_gan_training_runs_TrainingRunId", x => x.TrainingRunId, "gan_training_runs", "Id", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gan_failure_modes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TrainingRunId = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Signal = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false),
                    Evidence = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Response = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Severity = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IllustratedInFixture = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gan_failure_modes", x => x.Id);
                    table.ForeignKey("FK_gan_failure_modes_gan_training_runs_TrainingRunId", x => x.TrainingRunId, "gan_training_runs", "Id", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gan_loss_observations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TrainingRunId = table.Column<Guid>(type: "uuid", nullable: false),
                    Epoch = table.Column<int>(type: "integer", nullable: false),
                    GeneratorLoss = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    DiscriminatorLoss = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    Interpretation = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gan_loss_observations", x => x.Id);
                    table.ForeignKey("FK_gan_loss_observations_gan_training_runs_TrainingRunId", x => x.TrainingRunId, "gan_training_runs", "Id", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex("IX_gan_concept_cards_Slug", "gan_concept_cards", "Slug", unique: true);
            migrationBuilder.CreateIndex("IX_gan_training_runs_Slug", "gan_training_runs", "Slug", unique: true);
            migrationBuilder.CreateIndex("IX_gan_epoch_snapshots_TrainingRunId_Epoch", "gan_epoch_snapshots", new[] { "TrainingRunId", "Epoch" }, unique: true);
            migrationBuilder.CreateIndex("IX_gan_failure_modes_TrainingRunId_Slug", "gan_failure_modes", new[] { "TrainingRunId", "Slug" }, unique: true);
            migrationBuilder.CreateIndex("IX_gan_loss_observations_TrainingRunId_Epoch", "gan_loss_observations", new[] { "TrainingRunId", "Epoch" }, unique: true);

            migrationBuilder.Sql("""
                UPDATE artifact_references
                SET "Sha256" = '731ac71de7cd89d5fff8dc71e3ed8c74b3a9421a8cbc8c2fbde387da0d1cf022'
                WHERE "Id" = '40000000-0000-0000-0000-000000000001';

                UPDATE artifact_references
                SET "Sha256" = 'd305922e1d660808ef91272259c3be71dc4e8fc8e5835258cfb6a8ffa666355e'
                WHERE "Id" = '40000000-0000-0000-0000-000000000002';
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE artifact_references
                SET "Sha256" = '994aaef22dddd48fd39215dec63ce04ec3fc52dcbb3e124e33407c088983f9eb'
                WHERE "Id" = '40000000-0000-0000-0000-000000000001';

                UPDATE artifact_references
                SET "Sha256" = 'd5149ce8609adc81f66d7ce248dac236116a92c523098fdaeec72ad6a3ac3034'
                WHERE "Id" = '40000000-0000-0000-0000-000000000002';
                """);

            migrationBuilder.DropTable(name: "gan_concept_cards");
            migrationBuilder.DropTable(name: "gan_epoch_snapshots");
            migrationBuilder.DropTable(name: "gan_failure_modes");
            migrationBuilder.DropTable(name: "gan_loss_observations");
            migrationBuilder.DropTable(name: "gan_training_runs");
        }
    }
}
