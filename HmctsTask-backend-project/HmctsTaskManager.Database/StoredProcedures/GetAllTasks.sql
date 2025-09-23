USE HmctsTaskManager;
GO

-- Get All Tasks
CREATE OR ALTER PROCEDURE dbo.GetAllTasks
AS
    SET NOCOUNT ON;

    SELECT Id, Title, Description, Status, DueDateTime, CreatedAt, UpdatedAt
    FROM dbo.Tasks
    ORDER BY CreatedAt DESC;
GO