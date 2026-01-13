using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgretmenPerformansTakip.Migrations
{
    /// <inheritdoc />
    public partial class AddGetActiveTeachersSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Tarafında Prosedür Oluşturuyoruz
            var sp = @"
                CREATE PROCEDURE sp_GetActiveTeachers
                AS
                BEGIN
                    -- Sadece aktif olan (silinmemiş) öğretmenleri getirir
                    SELECT * FROM Teachers WHERE IsActive = 1 ORDER BY FirstName
                END
            ";

            migrationBuilder.Sql(sp);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE sp_GetActiveTeachers");
        }
    }
}
