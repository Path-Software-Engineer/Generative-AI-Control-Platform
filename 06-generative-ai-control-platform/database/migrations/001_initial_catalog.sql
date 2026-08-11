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
COMMIT;
