using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;

namespace OgretmenPerformansTakip.Providers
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

            // 2. Extension metodu kullanarak DTO'ya dönüştür (Daha temiz kod)
            return teachers.Select(t => t.ToDetailDTO())
                           .OrderByDescending(x => x.AverageScore)
                           .ToList();
        }
    }
}