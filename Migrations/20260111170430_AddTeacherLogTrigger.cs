using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgretmenPerformansTakip.Migrations
{
    public partial class AddTeacherLogTrigger : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Tetikleyicisi (Trigger) Oluşturma Komutu
            var createTriggerSql = @"
                CREATE TRIGGER trg_Teachers_Log
                ON Teachers
                AFTER INSERT, UPDATE, DELETE
                AS
                BEGIN
                    DECLARE @Action NVARCHAR(10);
                    DECLARE @Desc NVARCHAR(500);
                    DECLARE @TeacherId INT;

                    -- İşlem Tipi Belirleme (INSERT, UPDATE veya DELETE)
                    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
                    BEGIN
                        SET @Action = 'UPDATE';
                        SELECT @TeacherId = TeacherId FROM inserted;
                        SET @Desc = 'Öğretmen güncellendi. ID: ' + CAST(@TeacherId AS NVARCHAR(20));
                    END
                    ELSE IF EXISTS (SELECT * FROM inserted)
                    BEGIN
                        SET @Action = 'INSERT';
                        SELECT @TeacherId = TeacherId FROM inserted;
                        SET @Desc = 'Yeni öğretmen eklendi. ID: ' + CAST(@TeacherId AS NVARCHAR(20));
                    END
                    ELSE IF EXISTS (SELECT * FROM deleted)
                    BEGIN
                        SET @Action = 'DELETE';
                        SELECT @TeacherId = TeacherId FROM deleted;
                        SET @Desc = 'Öğretmen silindi. ID: ' + CAST(@TeacherId AS NVARCHAR(20));
                    END
                    ELSE
                        RETURN; -- İşlem yoksa çık

                    -- Log Tablosuna Kayıt At
                    INSERT INTO Logs_Table (ActionType, TableName, LogDate, Description)
                    VALUES (@Action, 'Teachers', GETDATE(), @Desc);
                END
            ";

            migrationBuilder.Sql(createTriggerSql);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Geri alırsak tetikleyiciyi sil
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_Teachers_Log");
        }
    }
}