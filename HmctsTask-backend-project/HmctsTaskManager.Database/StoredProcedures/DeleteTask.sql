USE HmctsTaskManager;
GO

-- Delete Task
CREATE OR ALTER PROCEDURE dbo.DeleteTask
    @Id INT
AS
    SET NOCOUNT ON;

    DELETE FROM dbo.Tasks WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
GO
