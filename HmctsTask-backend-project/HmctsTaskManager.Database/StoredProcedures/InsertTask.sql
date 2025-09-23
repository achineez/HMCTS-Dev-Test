USE HmctsTaskManager;
GO

-- Create Task
CREATE OR ALTER PROCEDURE dbo.InsertTask
    @Title        NVARCHAR(200),
    @Description  NVARCHAR(1000) = NULL,
    @Status       INT,
    @DueDateTime  DATETIME2(3),
    @Id           INT OUTPUT
AS
    SET NOCOUNT ON;

    INSERT INTO dbo.Tasks (Title, Description, Status, DueDateTime)
    VALUES (@Title, @Description, @Status, @DueDateTime);

    SET @Id = SCOPE_IDENTITY();
GO