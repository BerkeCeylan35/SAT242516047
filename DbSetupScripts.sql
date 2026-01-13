IF NOT EXISTS (SELECT * FROM sys.types WHERE is_user_defined = 1 AND name = 'MetinTip')
BEGIN
    CREATE TYPE [dbo].[MetinTip] FROM [nvarchar](100) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Logs_Table]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Logs_Table](
        [LogId] [int] IDENTITY(1,1) NOT NULL,
        [ActionType] [nvarchar](50) NULL,
        [TableName] [nvarchar](50) NULL,
        [LogDate] [datetime] DEFAULT GETDATE(),
        [Description] [nvarchar](max) NULL,
        PRIMARY KEY CLUSTERED ([LogId] ASC)
    )
END
GO


CREATE OR ALTER PROCEDURE [dbo].[sp_InsertTeacher]
    @FirstName nvarchar(50),
    @LastName nvarchar(50),
    @Branch nvarchar(50),
    @SicilNo nvarchar(20),
    @CreatedBy nvarchar(100)
AS
BEGIN
    INSERT INTO Teachers (FirstName, LastName, Branch, SicilNo, UserId, IsActive)
    VALUES (@FirstName, @LastName, @Branch, @SicilNo, @CreatedBy, 1)
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateTeacher]
    @TeacherId int,
    @FirstName nvarchar(50),
    @LastName nvarchar(50),
    @Branch nvarchar(50),
    @SicilNo nvarchar(20)
AS
BEGIN
    UPDATE Teachers
    SET FirstName = @FirstName,
        LastName = @LastName,
        Branch = @Branch,
        SicilNo = @SicilNo
    WHERE TeacherId = @TeacherId
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_DeleteTeacher]
    @TeacherId int
AS
BEGIN
    UPDATE Teachers
    SET IsActive = 0
    WHERE TeacherId = @TeacherId
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_GetActiveTeachers]
AS
BEGIN
    SELECT * FROM Teachers WHERE IsActive = 1 ORDER BY TeacherId DESC
END
GO

CREATE OR ALTER TRIGGER [dbo].[trg_Teacher_Audit]
ON [dbo].[Teachers]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    DECLARE @Action nvarchar(50);
    
    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        IF EXISTS (SELECT * FROM deleted)
            SET @Action = 'UPDATE';
        ELSE
            SET @Action = 'INSERT';
    END
    ELSE
        SET @Action = 'DELETE';

    INSERT INTO Logs_Table (ActionType, TableName, Description)
    VALUES (@Action, 'Teachers', 'Teachers tablosunda işlem yapıldı.');
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_GetTeachers_Dynamic]
    @SearchText nvarchar(100) = NULL,
    @Branch nvarchar(100) = NULL,
    @PageNumber int = 1,
    @PageSize int = 10,
    @OrderBy nvarchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT *
    FROM Teachers
    WHERE IsActive = 1
      AND (@SearchText IS NULL OR (FirstName LIKE '%' + @SearchText + '%' OR LastName LIKE '%' + @SearchText + '%' OR SicilNo LIKE '%' + @SearchText + '%'))
      AND (@Branch IS NULL OR Branch = @Branch)
    ORDER BY 
        CASE WHEN @OrderBy = 'NameDesc' THEN FirstName END DESC,
        CASE WHEN @OrderBy = 'BranchAsc' THEN Branch END ASC,
        CASE WHEN @OrderBy = 'BranchDesc' THEN Branch END DESC,
        CASE WHEN @OrderBy = 'SicilAsc' THEN SicilNo END ASC,
        CASE WHEN @OrderBy = 'SicilDesc' THEN SicilNo END DESC,
        FirstName ASC -- Default (NameAsc)
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_GetBranches]
AS
BEGIN
    SELECT DISTINCT Branch FROM Teachers WHERE IsActive = 1 AND Branch IS NOT NULL AND Branch <> '' ORDER BY Branch
END
GO