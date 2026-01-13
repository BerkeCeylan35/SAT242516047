using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;

namespace Providers
{
    public class ReportProvider
    {
        private readonly IUnitOfWork _uow;

        public ReportProvider(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // Artık DTO yerine senin Vw sınıfını döndürüyoruz
        public async Task<List<VwTeacherPerformanceSummary>> GetReportAsync()
        {
            // View zaten veritabanında hazır, direkt çekiyoruz!
            return await _uow.Context.VwTeacherPerformanceSummaries
                                     .AsNoTracking()
                                     .OrderByDescending(x => x.AverageScore)
                                     .ToListAsync();
        }

        // Detaylı raporu getiren yeni metodumuz
        public async Task<List<TeacherDetailDTO>> GetDetailedReportAsync()
        {
            // 1. Öğretmenleri, Puanlarını ve Puanın Kriter ismini çek
            var teachers = await _uow.Context.Teachers
                                     .Include(t => t.TeacherPerformances)
                                     .ThenInclude(tp => tp.Criteria) // Kriter ismini de al
                                     .Where(t => t.IsActive == true)
                                     .AsNoTracking()
                                     .ToListAsync();

            var reportList = new List<TeacherDetailDTO>();

            // 2. Veriyi DTO'ya dönüştür
            foreach (var t in teachers)
            {
                double avg = 0;
                if (t.TeacherPerformances.Count > 0)
                {
                    avg = t.TeacherPerformances.Average(p => p.Score);
                }

                var dto = new TeacherDetailDTO
                {
                    TeacherId = t.TeacherId,
                    FullName = $"{t.FirstName} {t.LastName}",
                    Branch = t.Branch,
                    SicilNo = t.SicilNo,
                    AverageScore = Math.Round(avg, 2),

                    // Detayları listeye ekle
                    Scores = t.TeacherPerformances.Select(p => new ScoreDetail
                    {
                        CriteriaName = p.Criteria?.CriteriaName ?? "Bilinmiyor",
                        Score = p.Score
                    }).ToList()
                };

                reportList.Add(dto);
            }

            // En yüksek puanlı en üstte olsun
            return reportList.OrderByDescending(x => x.AverageScore).ToList();
        }
    }
}