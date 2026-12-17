-- Exécuter dans la base de simulation. Compte fictif uniquement.
IF OBJECT_ID(N'dbo.Gestionnaires', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Gestionnaires (
        Id int IDENTITY PRIMARY KEY,
        Courriel nvarchar(254) NOT NULL UNIQUE,
        Sel varbinary(16) NOT NULL,
        Empreinte varbinary(32) NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Gestionnaires WHERE Courriel = N'gestion@tp3.test')
    INSERT INTO dbo.Gestionnaires (Courriel, Sel, Empreinte)
    VALUES (N'gestion@tp3.test', 0x7b8a3d867832df630aa52b89a52ed078, 0x00116566c43d8695141264df4ddc06fc1c1de954ffd55d930783d4bc2ac529d3);
