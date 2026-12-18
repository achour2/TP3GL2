-- SQL Server 2022. Installer dans une base neuve ou compléter les tables manquantes.
IF DB_ID(N'TP3GL') IS NULL
    EXEC(N'CREATE DATABASE [TP3GL]');
GO
USE [TP3GL];
GO
IF DB_NAME() <> N'TP3GL' THROW 50001, N'Base incorrecte.', 1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Cartes reconnues par les bornes.
IF OBJECT_ID(N'dbo.Abonnements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Abonnements] (
        [Id] int NOT NULL IDENTITY,
        [Numero] nvarchar(450) NOT NULL,
        [Expiration] date NOT NULL,
        CONSTRAINT [PK_Abonnements] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_Abonnements_Numero] UNIQUE ([Numero])
    );
END;

-- Comptes de gestion. Le mot de passe reste hors de la base.
IF OBJECT_ID(N'dbo.Gestionnaires', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Gestionnaires] (
        [Id] int NOT NULL IDENTITY,
        [Courriel] nvarchar(254) NOT NULL,
        [Sel] varbinary(16) NOT NULL,
        [Empreinte] varbinary(32) NOT NULL,
        CONSTRAINT [PK_Gestionnaires] PRIMARY KEY ([Id])
    );
END;

-- Les deux types de séjour partagent la table. Le ticket conserve les tarifs de son entrée.
IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Transactions] (
        [Id] int NOT NULL IDENTITY,
        [Numero] uniqueidentifier NOT NULL,
        [Entree] datetime2 NOT NULL,
        [PassageEntree] datetime2 NULL,
        [Sortie] datetime2 NULL,
        [Discriminator] nvarchar(21) NOT NULL,
        [NumeroCarte] nvarchar(450) NULL,
        [TarifEntree_HeureFinSemaine] decimal(10,2) NULL,
        [TarifEntree_HeureSemaine] decimal(10,2) NULL,
        [TarifEntree_PlafondFinSemaine] decimal(10,2) NULL,
        [TarifEntree_PlafondSemaine] decimal(10,2) NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_Transactions_Numero] UNIQUE ([Numero]),
        CONSTRAINT [FK_Transactions_Abonnements_NumeroCarte] FOREIGN KEY ([NumeroCarte]) REFERENCES dbo.[Abonnements] ([Numero]) ON DELETE CASCADE,
        CONSTRAINT [CK_Transactions] CHECK (([PassageEntree] IS NULL OR [PassageEntree] >= [Entree]) AND ([Sortie] IS NULL OR ([PassageEntree] IS NOT NULL
            AND [Sortie] >= [PassageEntree])))
    );
END;

-- Une autorisation absente correspond à une barrière fermée.
IF OBJECT_ID(N'dbo.Barrieres', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Barrieres] (
        [Id] int NOT NULL IDENTITY,
        [TransactionId] int NULL,
        CONSTRAINT [PK_Barrieres] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Barrieres_Transactions_TransactionId] FOREIGN KEY ([TransactionId]) REFERENCES dbo.[Transactions] ([Id]) ON DELETE NO ACTION
    );
END;

-- Un seul paiement accepté par ticket. Mode 0 = débit, 1 = crédit.
IF OBJECT_ID(N'dbo.Paiements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Paiements] (
        [Id] int NOT NULL IDENTITY,
        [NumeroTicket] uniqueidentifier NOT NULL,
        [Date] datetime2 NOT NULL,
        [Montant] decimal(10,2) NOT NULL,
        [Mode] int NOT NULL,
        CONSTRAINT [PK_Paiements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Paiements_Transactions_NumeroTicket] FOREIGN KEY ([NumeroTicket]) REFERENCES dbo.[Transactions] ([Numero]) ON DELETE CASCADE,
        CONSTRAINT [CK_Paiements] CHECK ([Montant] >= 0
            AND [Mode] IN (0, 1))
    );
END;

-- Les deux références identifient le sens de chaque barrière.
IF OBJECT_ID(N'dbo.Stationnements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Stationnements] (
        [Id] int NOT NULL IDENTITY,
        [Presents] int NOT NULL,
        [EntreeId] int NOT NULL,
        [SortieId] int NOT NULL,
        [TarifActuel_HeureFinSemaine] decimal(10,2) NOT NULL,
        [TarifActuel_HeureSemaine] decimal(10,2) NOT NULL,
        [TarifActuel_PlafondFinSemaine] decimal(10,2) NOT NULL,
        [TarifActuel_PlafondSemaine] decimal(10,2) NOT NULL,
        CONSTRAINT [PK_Stationnements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Stationnements_Barrieres_EntreeId] FOREIGN KEY ([EntreeId]) REFERENCES dbo.[Barrieres] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Stationnements_Barrieres_SortieId] FOREIGN KEY ([SortieId]) REFERENCES dbo.[Barrieres] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [CK_Stationnements] CHECK ([Presents] BETWEEN 0 AND 100
            AND [EntreeId] <> [SortieId]
            AND [TarifActuel_HeureSemaine] >= 0
            AND [TarifActuel_HeureFinSemaine] >= 0
            AND [TarifActuel_PlafondSemaine] >= 0
            AND [TarifActuel_PlafondFinSemaine] >= 0)
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Barrieres') AND name = N'IX_Barrieres_TransactionId')
BEGIN
    CREATE INDEX [IX_Barrieres_TransactionId] ON dbo.[Barrieres] ([TransactionId]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Gestionnaires') AND name = N'IX_Gestionnaires_Courriel')
BEGIN
    CREATE UNIQUE INDEX [IX_Gestionnaires_Courriel] ON dbo.[Gestionnaires] ([Courriel]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Paiements') AND name = N'IX_Paiements_NumeroTicket')
BEGIN
    CREATE UNIQUE INDEX [IX_Paiements_NumeroTicket] ON dbo.[Paiements] ([NumeroTicket]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Stationnements') AND name = N'IX_Stationnements_EntreeId')
BEGIN
    CREATE INDEX [IX_Stationnements_EntreeId] ON dbo.[Stationnements] ([EntreeId]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Stationnements') AND name = N'IX_Stationnements_SortieId')
BEGIN
    CREATE INDEX [IX_Stationnements_SortieId] ON dbo.[Stationnements] ([SortieId]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Transactions') AND name = N'IX_Transactions_NumeroCarte')
BEGIN
    CREATE INDEX [IX_Transactions_NumeroCarte] ON dbo.[Transactions] ([NumeroCarte]);
END;

COMMIT TRANSACTION;
