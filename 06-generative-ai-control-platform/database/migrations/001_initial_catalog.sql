CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE TABLE audit_entries (
        "Id" uuid NOT NULL,
        "Actor" character varying(160) NOT NULL,
        "Action" character varying(120) NOT NULL,
        "ResourceType" character varying(120) NOT NULL,
        "ResourceId" character varying(160) NOT NULL,
        "CorrelationId" character varying(160) NOT NULL,
        "OccurredAt" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_audit_entries" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE TABLE model_families (
        "Id" uuid NOT NULL,
        "Slug" character varying(64) NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Summary" character varying(800) NOT NULL,
        "CoreMechanism" character varying(400) NOT NULL,
        "Accent" character varying(16) NOT NULL,
        "DisplayOrder" integer NOT NULL,
        "Version" character varying(32) NOT NULL,
        "PublishedAt" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_model_families" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE TABLE safety_notes (
        "Id" uuid NOT NULL,
        "Slug" character varying(96) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Risk" character varying(1000) NOT NULL,
        "Control" character varying(1000) NOT NULL,
        "Limitation" character varying(1000) NOT NULL,
        "Severity" character varying(32) NOT NULL,
        "Version" character varying(32) NOT NULL,
        CONSTRAINT "PK_safety_notes" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE TABLE model_notes (
        "Id" uuid NOT NULL,
        "FamilyId" uuid NOT NULL,
        "Slug" character varying(96) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Summary" character varying(1200) NOT NULL,
        "InterpretationBoundary" character varying(800) NOT NULL,
        "Version" character varying(32) NOT NULL,
        "DisplayOrder" integer NOT NULL,
        "Status" character varying(32) NOT NULL,
        "PublishedAt" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_model_notes" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_model_notes_model_families_FamilyId" FOREIGN KEY ("FamilyId") REFERENCES model_families ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE TABLE artifact_references (
        "Id" uuid NOT NULL,
        "ModelNoteId" uuid NOT NULL,
        "Label" character varying(160) NOT NULL,
        "Uri" character varying(500) NOT NULL,
        "Sha256" character(64) NOT NULL,
        "Provenance" character varying(800) NOT NULL,
        CONSTRAINT "PK_artifact_references" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_artifact_references_model_notes_ModelNoteId" FOREIGN KEY ("ModelNoteId") REFERENCES model_notes ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE TABLE model_note_stages (
        "Id" uuid NOT NULL,
        "ModelNoteId" uuid NOT NULL,
        "Position" integer NOT NULL,
        "Label" character varying(120) NOT NULL,
        "Description" character varying(800) NOT NULL,
        CONSTRAINT "PK_model_note_stages" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_model_note_stages_model_notes_ModelNoteId" FOREIGN KEY ("ModelNoteId") REFERENCES model_notes ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE INDEX "IX_artifact_references_ModelNoteId" ON artifact_references ("ModelNoteId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE INDEX "IX_audit_entries_CorrelationId" ON audit_entries ("CorrelationId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_model_families_Slug" ON model_families ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_model_note_stages_ModelNoteId_Position" ON model_note_stages ("ModelNoteId", "Position");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE INDEX "IX_model_notes_FamilyId" ON model_notes ("FamilyId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_model_notes_Slug" ON model_notes ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_safety_notes_Slug" ON safety_notes ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260809012149_InitialCatalog') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20260809012149_InitialCatalog', '9.0.4');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE TABLE gan_concept_cards (
        "Id" uuid NOT NULL,
        "Slug" character varying(96) NOT NULL,
        "Role" character varying(80) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Description" character varying(1000) NOT NULL,
        "TrainingResponsibility" character varying(1000) NOT NULL,
        "InterpretationBoundary" character varying(1000) NOT NULL,
        "DisplayOrder" integer NOT NULL,
        "Version" character varying(32) NOT NULL,
        CONSTRAINT "PK_gan_concept_cards" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE TABLE gan_training_runs (
        "Id" uuid NOT NULL,
        "Slug" character varying(120) NOT NULL,
        "Name" character varying(180) NOT NULL,
        "Dataset" character varying(240) NOT NULL,
        "Architecture" character varying(500) NOT NULL,
        "LatentDimensions" integer NOT NULL,
        "TotalEpochs" integer NOT NULL,
        "Status" character varying(32) NOT NULL,
        "EvidenceKind" character varying(48) NOT NULL,
        "SourceReference" character varying(500) NOT NULL,
        "EvidenceBoundary" character varying(1200) NOT NULL,
        "Version" character varying(32) NOT NULL,
        "RegisteredAt" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_gan_training_runs" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE TABLE gan_epoch_snapshots (
        "Id" uuid NOT NULL,
        "TrainingRunId" uuid NOT NULL,
        "Epoch" integer NOT NULL,
        "SampleUri" character varying(500) NOT NULL,
        "Sha256" character(64) NOT NULL,
        "Caption" character varying(500) NOT NULL,
        "DiversityNote" character varying(800) NOT NULL,
        "IsReferenceOnly" boolean NOT NULL,
        CONSTRAINT "PK_gan_epoch_snapshots" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_gan_epoch_snapshots_gan_training_runs_TrainingRunId" FOREIGN KEY ("TrainingRunId") REFERENCES gan_training_runs ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE TABLE gan_failure_modes (
        "Id" uuid NOT NULL,
        "TrainingRunId" uuid NOT NULL,
        "Slug" character varying(96) NOT NULL,
        "Title" character varying(180) NOT NULL,
        "Signal" character varying(800) NOT NULL,
        "Evidence" character varying(1000) NOT NULL,
        "Response" character varying(1000) NOT NULL,
        "Severity" character varying(32) NOT NULL,
        "IllustratedInFixture" boolean NOT NULL,
        CONSTRAINT "PK_gan_failure_modes" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_gan_failure_modes_gan_training_runs_TrainingRunId" FOREIGN KEY ("TrainingRunId") REFERENCES gan_training_runs ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE TABLE gan_loss_observations (
        "Id" uuid NOT NULL,
        "TrainingRunId" uuid NOT NULL,
        "Epoch" integer NOT NULL,
        "GeneratorLoss" numeric(8,4) NOT NULL,
        "DiscriminatorLoss" numeric(8,4) NOT NULL,
        "Interpretation" character varying(800) NOT NULL,
        CONSTRAINT "PK_gan_loss_observations" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_gan_loss_observations_gan_training_runs_TrainingRunId" FOREIGN KEY ("TrainingRunId") REFERENCES gan_training_runs ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE UNIQUE INDEX "IX_gan_concept_cards_Slug" ON gan_concept_cards ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE UNIQUE INDEX "IX_gan_training_runs_Slug" ON gan_training_runs ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE UNIQUE INDEX "IX_gan_epoch_snapshots_TrainingRunId_Epoch" ON gan_epoch_snapshots ("TrainingRunId", "Epoch");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE UNIQUE INDEX "IX_gan_failure_modes_TrainingRunId_Slug" ON gan_failure_modes ("TrainingRunId", "Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    CREATE UNIQUE INDEX "IX_gan_loss_observations_TrainingRunId_Epoch" ON gan_loss_observations ("TrainingRunId", "Epoch");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    UPDATE artifact_references
    SET "Sha256" = '731ac71de7cd89d5fff8dc71e3ed8c74b3a9421a8cbc8c2fbde387da0d1cf022'
    WHERE "Id" = '40000000-0000-0000-0000-000000000001';

    UPDATE artifact_references
    SET "Sha256" = 'd305922e1d660808ef91272259c3be71dc4e8fc8e5835258cfb6a8ffa666355e'
    WHERE "Id" = '40000000-0000-0000-0000-000000000002';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811130000_AddGanProgressBoard') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20260811130000_AddGanProgressBoard', '9.0.4');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE TABLE adapter_registrations (
        "Id" uuid NOT NULL,
        "Slug" character varying(120) NOT NULL,
        "Name" character varying(180) NOT NULL,
        "ExecutionMode" character varying(48) NOT NULL,
        "ModelVersion" character varying(64) NOT NULL,
        "PolicyVersion" character varying(64) NOT NULL,
        "SourceReference" character varying(500) NOT NULL,
        "EvidenceBoundary" character varying(1200) NOT NULL,
        "IsEnabled" boolean NOT NULL,
        CONSTRAINT "PK_adapter_registrations" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE TABLE condition_assets (
        "Id" uuid NOT NULL,
        "Slug" character varying(120) NOT NULL,
        "Label" character varying(180) NOT NULL,
        "Kind" character varying(32) NOT NULL,
        "Uri" character varying(500) NOT NULL,
        "Sha256" character(64) NOT NULL,
        "Provenance" character varying(1000) NOT NULL,
        "Version" character varying(32) NOT NULL,
        "Width" integer NOT NULL,
        "Height" integer NOT NULL,
        CONSTRAINT "PK_condition_assets" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE TABLE generation_jobs (
        "Id" uuid NOT NULL,
        "AdapterRegistrationId" uuid NOT NULL,
        "ConditionAssetId" uuid NOT NULL,
        "Prompt" character varying(400) NOT NULL,
        "NegativePrompt" character varying(400) NOT NULL,
        "Seed" bigint NOT NULL,
        "Steps" integer NOT NULL,
        "GuidanceScale" numeric(5,2) NOT NULL,
        "IdempotencyKey" character varying(100) NOT NULL,
        "CorrelationId" character varying(160) NOT NULL,
        "Attempt" integer NOT NULL,
        "Status" character varying(32) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CompletedAt" timestamp with time zone,
        "EvidenceBoundary" character varying(1200) NOT NULL,
        "Version" character varying(32) NOT NULL,
        CONSTRAINT "PK_generation_jobs" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_generation_jobs_adapter_registrations_AdapterRegistrationId" FOREIGN KEY ("AdapterRegistrationId") REFERENCES adapter_registrations ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_generation_jobs_condition_assets_ConditionAssetId" FOREIGN KEY ("ConditionAssetId") REFERENCES condition_assets ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE TABLE generation_outputs (
        "Id" uuid NOT NULL,
        "GenerationJobId" uuid NOT NULL,
        "Position" integer NOT NULL,
        "Uri" character varying(500) NOT NULL,
        "Sha256" character(64) NOT NULL,
        "Caption" character varying(500) NOT NULL,
        "Provenance" character varying(1200) NOT NULL,
        "EvidenceKind" character varying(48) NOT NULL,
        "IsReferenceOnly" boolean NOT NULL,
        CONSTRAINT "PK_generation_outputs" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_generation_outputs_generation_jobs_GenerationJobId" FOREIGN KEY ("GenerationJobId") REFERENCES generation_jobs ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE TABLE safety_evaluations (
        "Id" uuid NOT NULL,
        "GenerationJobId" uuid NOT NULL,
        "Outcome" character varying(48) NOT NULL,
        "CriteriaVersion" character varying(64) NOT NULL,
        "Finding" character varying(1000) NOT NULL,
        "Limitation" character varying(1000) NOT NULL,
        "EvaluatedAt" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_safety_evaluations" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_safety_evaluations_generation_jobs_GenerationJobId" FOREIGN KEY ("GenerationJobId") REFERENCES generation_jobs ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE UNIQUE INDEX "IX_adapter_registrations_Slug" ON adapter_registrations ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE UNIQUE INDEX "IX_condition_assets_Slug" ON condition_assets ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE INDEX "IX_generation_jobs_AdapterRegistrationId" ON generation_jobs ("AdapterRegistrationId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE INDEX "IX_generation_jobs_ConditionAssetId" ON generation_jobs ("ConditionAssetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE INDEX "IX_generation_jobs_CorrelationId" ON generation_jobs ("CorrelationId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE UNIQUE INDEX "IX_generation_jobs_IdempotencyKey" ON generation_jobs ("IdempotencyKey");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE UNIQUE INDEX "IX_generation_outputs_GenerationJobId_Position" ON generation_outputs ("GenerationJobId", "Position");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    CREATE UNIQUE INDEX "IX_safety_evaluations_GenerationJobId_CriteriaVersion" ON safety_evaluations ("GenerationJobId", "CriteriaVersion");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260811190000_AddConditionedGenerationControlPanel') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20260811190000_AddConditionedGenerationControlPanel', '9.0.4');
    END IF;
END $EF$;
COMMIT;
