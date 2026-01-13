using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace OgretmenPerformansTakip.Providers
{
    public class CompositeLogger : ILogger
    {
        private readonly IEnumerable<ILogger> _loggers;

        public CompositeLogger(IEnumerable<ILogger> loggers)
        {
            _loggers = loggers;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            foreach (var logger in _loggers)
            {
                logger.Log(logLevel, eventId, state, exception, formatter);
            }
        }
    }
    public class CompositeLoggerProvider : ILoggerProvider
    {
        private readonly IEnumerable<ILoggerProvider> _providers;

        public CompositeLoggerProvider(IEnumerable<ILoggerProvider> providers)
        {
            _providers = providers;
        }

        public ILogger CreateLogger(string categoryName)
        {
            var loggers = new List<ILogger>();
            foreach (var provider in _providers)
            {
                loggers.Add(provider.CreateLogger(categoryName));
            }
            return new CompositeLogger(loggers);
        }

        public void Dispose()
        {
            foreach (var provider in _providers)
            {
                provider.Dispose();
            }
        }
    }
}