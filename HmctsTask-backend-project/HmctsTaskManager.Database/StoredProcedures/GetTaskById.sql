USE HmctsTaskManager;
GO

-- Get Task By Id
CREATE OR ALTER PROCEDURE dbo.GetTaskById
    @Id INT
AS
    SET NOCOUNT ON;

    SELECT Id, Title, Description, Status, DueDateTime, CreatedAt, UpdatedAt
    FROM dbo.Tasks
    WHERE Id = @Id;
GO