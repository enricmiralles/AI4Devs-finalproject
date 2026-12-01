using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>Guarda en memoria los avisos y errores que escribe la app, para comprobar que quedan en el log.</summary>
    public sealed class LogDePrueba : ILoggerProvider
    {
        private readonly ConcurrentQueue<string> avisos = new();

        public IReadOnlyCollection<string> Avisos => this.avisos.ToArray();

        public ILogger CreateLogger(string categoryName) => new Registro(categoryName, this.avisos);

        public void Dispose()
        {
        }

        private sealed class Registro(string categoria, ConcurrentQueue<string> avisos) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (this.IsEnabled(logLevel))
                {
                    avisos.Enqueue($"{categoria}: {formatter(state, exception)}");
                }
            }
        }
    }
}
