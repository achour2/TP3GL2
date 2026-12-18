-- Données de démonstration uniquement. Les séjours existants sont conservés.
USE [TP3GL];
GO
IF DB_NAME() <> N'TP3GL' THROW 50001, N'Base incorrecte.', 1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Créer les barrières fermées seulement au premier démarrage.
IF NOT EXISTS (SELECT 1 FROM dbo.Stationnements)
BEGIN
    INSERT INTO dbo.Barrieres (TransactionId) VALUES (NULL);
    DECLARE @Entree int = SCOPE_IDENTITY();
    INSERT INTO dbo.Barrieres (TransactionId) VALUES (NULL);
    DECLARE @Sortie int = SCOPE_IDENTITY();

    -- La capacité de 100 places est définie dans Stationnement.Capacite.
    INSERT INTO dbo.Stationnements
        (Presents, EntreeId, SortieId,
         TarifActuel_HeureSemaine, TarifActuel_PlafondSemaine,
         TarifActuel_HeureFinSemaine, TarifActuel_PlafondFinSemaine)
    VALUES (0, @Entree, @Sortie, 5, 20, 3, 15);
END;

-- Deux cartes valides pour la simulation de 2026 et une carte expirée.
INSERT INTO dbo.Abonnements (Numero, Expiration)
SELECT carte.Numero, carte.Expiration
FROM (VALUES (N'ABO001', '20991231'), (N'ABO002', '20991231'),
             (N'ABO003', '20201231')) AS carte(Numero, Expiration)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Abonnements a WHERE a.Numero = carte.Numero);

-- Conserver le compte existant si le script est relancé.
IF NOT EXISTS (SELECT 1 FROM dbo.Gestionnaires WHERE Courriel = N'gestion@tp3.test')
    INSERT INTO dbo.Gestionnaires (Courriel, Sel, Empreinte)
    VALUES (N'gestion@tp3.test', 0x7b8a3d867832df630aa52b89a52ed078, 0x00116566c43d8695141264df4ddc06fc1c1de954ffd55d930783d4bc2ac529d3);
COMMIT TRANSACTION;
