using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;
using System;
using System.Threading.Tasks;

namespace OgretmenPerformansTakip.Providers
{
    // Logger'ı sisteme tanıtan Provider sınıfı
    public class AsyncDbLoggerProvider : ILoggerProvider
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public AsyncDbLoggerProvider(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new AsyncDbLogger(_scopeFactory, categoryName);
        }

        public void Dispose() { }
    }

    // Gerçek loglama işini yapan sınıf
    public class AsyncDbLogger : ILogger
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _categoryName;

        public AsyncDbLogger(IServiceScopeFactory scopeFactory, string categoryName)
        {
            _scopeFactory = scopeFactory;
            _categoryName = categoryName;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel)
        {
            // Veritabanını çok şişirmemek için sadece Warning ve üzeri (Error, Critical) logları kaydediyoruz.
            // İsterseniz LogLevel.Information yaparak her şeyi kaydedebilirsiniz.
            return logLevel >= LogLevel.Warning;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;

            var message = formatter(state, exception);

            // Loglama işlemi ana thread'i bloklamasın diye Task.Run ile (Fire-and-Forget) yapıyoruz.
            Task.Run(async () =>
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<OgretmenContext>();

                        var log = new LogEntry
                        {
                            ActionType = logLevel.ToString(),
                            TableName = "System", // Sistem logu
                            LogDate = DateTime.Now,
                            Description = $"[{_categoryName}] {message} {(exception != null ? exception.Message : "")}"
                        };

                        context.LogEntries.Add(log);
                        await context.SaveChangesAsync();
                    }
                }
                catch
                {
                    // Loglama hatası uygulamayı durdurmamalı
                }
            });
        }
    }
}