using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;

namespace OgretmenPerformansTakip.Providers
{
    public class LogProvider
    {
        private readonly IUnitOfWork _uow;

        public LogProvider(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<LogEntry>> GetLogsAsync()
        {
            return await _uow.Context.LogEntries
                                     .AsNoTracking()
                                     .OrderByDescending(l => l.LogDate)
                                     .Take(100) // Performans için son 100 kayıt
                                     .ToListAsync();
        }
    }
}