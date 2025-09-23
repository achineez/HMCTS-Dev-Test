USE HmctsTaskManager;
GO

IF OBJECT_ID(N'dbo.Tasks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tasks
    (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        Title         NVARCHAR(200)      NOT NULL,
        Description   NVARCHAR(1000)     NULL,
        Status        INT                NOT NULL, -- matches TaskState enum
        DueDateTime   DATETIME2(3)       NOT NULL,
        CreatedAt     DATETIME2(3)       NOT NULL CONSTRAINT DF_Tasks_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt     DATETIME2(3)       NOT NULL CONSTRAINT DF_Tasks_UpdatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Tasks_SetUpdatedAt
ON dbo.Tasks
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE t
    SET UpdatedAt = SYSUTCDATETIME()
    FROM dbo.Tasks t
    INNER JOIN inserted i ON t.Id = i.Id;
END;
GO
