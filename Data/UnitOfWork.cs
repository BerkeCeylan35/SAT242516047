using OgretmenPerformansTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace OgretmenPerformansTakip.Data
{
    // Önce Interface (Soyutlama) - Standart kuraldır
    public interface IUnitOfWork : IDisposable
    {
        OgretmenContext Context { get; }
        Task SaveAsync();
    }

    // Şimdi Gerçek İş Sınıfı
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OgretmenContext _context;

        public UnitOfWork(OgretmenContext context)
        {
            _context = context;
        }

        // Context'i dışarıya (Provider'a) açıyoruz
        public OgretmenContext Context => _context;

        // Değişiklikleri veritabanına kaydetmek için tek bir komut
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}