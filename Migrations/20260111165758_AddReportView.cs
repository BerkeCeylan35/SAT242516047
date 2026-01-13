using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgretmenPerformansTakip.Migrations
{
    /// <inheritdoc />
    public partial class AddReportView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // BU KODU UP METODUNUN İÇİNE YAPIŞTIR:
            var sql = @"
                CREATE VIEW vw_TeacherPerformanceSummary AS
                SELECT 
                    t.TeacherId,
                    t.FirstName,
                    t.LastName,
                    t.Branch,
                    t.SicilNo,
                    -- Puan yoksa 0, varsa ortalamasını al
                    CAST(ISNULL(AVG(CAST(tp.Score AS FLOAT)), 0) AS FLOAT) as AverageScore,
                    COUNT(tp.PerformanceId) as GradedCriteriaCount
                FROM Teachers t
                LEFT JOIN TeacherPerformance tp ON t.TeacherId = tp.TeacherId
                WHERE t.IsActive = 1
                GROUP BY t.TeacherId, t.FirstName, t.LastName, t.Branch, t.SicilNo
            ";

            migrationBuilder.Sql(sql);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Geri almak istersek silmesi için:
            migrationBuilder.Sql("DROP VIEW vw_TeacherPerformanceSummary");
        }
    }
}
