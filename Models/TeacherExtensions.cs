using System;
using System.Collections.Generic;
using System.Linq;

namespace OgretmenPerformansTakip.Models
{
    public static class TeacherExtensions
    {
        // Öğretmenin tam adını getiren extension
        public static string GetFullName(this Teacher teacher)
        {
            return $"{teacher.FirstName} {teacher.LastName}";
        }

        // Öğretmen Entity'sini DTO'ya çeviren extension (Mapping)
        // Bu sayede ReportProvider içindeki kod kalabalığı azalır.
        public static TeacherDetailDTO ToDetailDTO(this Teacher teacher)
        {
            double avg = 0;
            if (teacher.TeacherPerformances != null && teacher.TeacherPerformances.Count > 0)
            {
                avg = teacher.TeacherPerformances.Average(p => p.Score);
            }

            return new TeacherDetailDTO
            {
                TeacherId = teacher.TeacherId,
                FullName = teacher.GetFullName(),
                Branch = teacher.Branch,
                SicilNo = teacher.SicilNo,
                AverageScore = Math.Round(avg, 2),
                Scores = teacher.TeacherPerformances?.Select(p => new ScoreDetail
                {
                    CriteriaName = p.Criteria?.CriteriaName ?? "Bilinmiyor",
                    Score = p.Score
                }).ToList() ?? new List<ScoreDetail>()
            };
        }
    }
}