using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgretmenPerformansTakip.Migrations
{
    /// <inheritdoc />
    public partial class CompleteTechnicalReqs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Önce Tipi Oluştur (Varsa hata vermesin diye kontrol ediyoruz)
            migrationBuilder.Sql("IF TYPE_ID(N'NameStyle') IS NULL CREATE TYPE [dbo].[NameStyle] FROM [nvarchar](50) NULL;");

            // 2. SP'yi Oluştur/Güncelle
            var spScript = @"
        CREATE OR ALTER PROCEDURE sp_InsertTeacher
            @FirstName NameStyle, 
            @LastName NameStyle,  
            @Branch nvarchar(50),
            @SicilNo nvarchar(20),
            @CreatedBy nvarchar(100) -- C# tarafındaki 'userId' buraya geliyor
        AS
        BEGIN
            -- DÜZELTME BURADA: UserId sütununa gelen parametreyi basıyoruz
            INSERT INTO Teachers (FirstName, LastName, Branch, SicilNo, IsActive, UserId)
            VALUES (@FirstName, @LastName, @Branch, @SicilNo, 1, @CreatedBy)
        END
    ";

            migrationBuilder.Sql(spScript);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE sp_InsertTeacher");
            migrationBuilder.Sql("DROP TYPE [dbo].[NameStyle]");
        }
    }
}
