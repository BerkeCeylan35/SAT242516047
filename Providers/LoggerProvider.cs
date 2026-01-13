using System.IO;
using OgretmenPerformansTakip.Data;
using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Models;

namespace OgretmenPerformansTakip.Providers
{
    public class LoggerProvider
    {
        private readonly OgretmenContext _context;

        public LoggerProvider(OgretmenContext context)
        {
            _context = context;
        }

        // 19-b: DbLogger (Veritabanına Log Atar)
        public async Task LogToDbAsync(string action, string description)
        {
            try
            {
                // Mevcut Logs_Table tablomuzu kullanıyoruz
                // Raw SQL ile atıyoruz ki trigger vs. karışmasın, saf log olsun.
                await _context.Database.ExecuteSqlRawAsync(
                    "INSERT INTO Logs_Table (ActionType, TableName, LogDate, Description) VALUES ({0}, {1}, GETDATE(), {2})",
                    action, "App_System", description);
            }
            catch { /* Log atarken hata olursa sistemi durdurma */ }
        }

        // 19-c: FileLogger (Metin Dosyasına Log Atar)
        public void LogToFile(string message)
        {
            try
            {
                string path = "AppLogs.txt"; // Proje klasöründe oluşur
                string logLine = $"{DateTime.Now}: {message}{Environment.NewLine}";
                File.AppendAllText(path, logLine);
            }
            catch { }
        }
    }
}