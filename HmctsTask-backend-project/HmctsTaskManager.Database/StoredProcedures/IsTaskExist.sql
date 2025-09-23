USE HmctsTaskManager;
GO

-- Check if Task Exists
CREATE OR ALTER PROCEDURE dbo.IsTaskExist
    @Id INT
AS
    SET NOCOUNT ON;

    SELECT 1 FROM dbo.Tasks WHERE Id = @Id;
GO