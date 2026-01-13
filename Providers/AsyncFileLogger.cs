using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace OgretmenPerformansTakip.Providers
{
    public class AsyncFileLoggerProvider : ILoggerProvider
    {
        private readonly string _filePath;

        public AsyncFileLoggerProvider(string filePath)
        {
            _filePath = filePath;
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new AsyncFileLogger(_filePath);
        }

        public void Dispose() { }
    }

    public class AsyncFileLogger : ILogger
    {
        private readonly string _filePath;
        private static readonly object _lock = new object();

        public AsyncFileLogger(string filePath)
        {
            _filePath = filePath;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;

            var message = formatter(state, exception);
            var logRecord = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{logLevel}] {message}{Environment.NewLine}";

            Task.Run(() =>
            {
                lock (_lock)
                {
                    try
                    {
                        File.AppendAllText(_filePath, logRecord);
                    }
                    catch
                    {
                    }
                }
            });
        }
    }
}