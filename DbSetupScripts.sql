-- BU SCRIPTI VERITABANINDA (SSMS UZERINDEN) BIR KEZ CALISTIRMAN YETERLIDIR.

-- MADDE 5: Kullanıcı Tanımlı Tip (UDT) Oluşturma
-- (Eğer yoksa oluşturur)
IF NOT EXISTS (SELECT * FROM sys.types WHERE is_user_defined = 1 AND name = 'MetinTip')
BEGIN
    CREATE TYPE [dbo].[MetinTip] FROM [nvarchar](100) NULL;
END
GO

-- MADDE 12: Log Tablosu (Trigger ve LoggerProvider için)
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

-- MADDE 11: Saklı Yordamlar (Stored Procedures)

-- 1. Ekleme SP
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

-- 2. Güncelleme SP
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

-- 3. Silme SP (Soft Delete)
CREATE OR ALTER PROCEDURE [dbo].[sp_DeleteTeacher]
    @TeacherId int
AS
BEGIN
    UPDATE Teachers
    SET IsActive = 0
    WHERE TeacherId = @TeacherId
END
GO

-- 4. Listeleme SP
CREATE OR ALTER PROCEDURE [dbo].[sp_GetActiveTeachers]
AS
BEGIN
    SELECT * FROM Teachers WHERE IsActive = 1 ORDER BY TeacherId DESC
END
GO

-- MADDE 12: Trigger (Tetikleyici) - Teachers tablosundaki değişimleri loglar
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