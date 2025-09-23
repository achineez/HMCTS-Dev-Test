USE HmctsTaskManager;
GO

-- Update Status
CREATE OR ALTER PROCEDURE dbo.UpdateTask
    @Id INT,
    @Status INT
AS
    SET NOCOUNT ON;

    UPDATE dbo.Tasks
    SET Status = @Status, UpdatedAt = SYSUTCDATETIME()
    WHERE Id = @Id;

    SELECT Id, Title, Description, Status, DueDateTime, CreatedAt, UpdatedAt
    FROM dbo.Tasks
    WHERE Id = @Id;
GO

