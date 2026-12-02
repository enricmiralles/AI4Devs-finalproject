namespace IrregularVerbs.Infrastructure.Persistence.LogDBContext
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Fábrica en tiempo de diseño para <c>dotnet ef</c> (ejecutar desde <c>src/</c>).
    /// </summary>
    public class LogDbContextFactory : IDesignTimeDbContextFactory<LogDbContext>
    {
        /// <inheritdoc/>
        public LogDbContext CreateDbContext(string[] args)
        {
            var configuration = ConfiguracionTiempoDiseno.Cargar();

            var connectionString = configuration.GetConnectionString("LogConnection")
                ?? configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<LogDbContext>();
            LogDbContext.ConfigurePostgreSql(optionsBuilder, connectionString);

            return new LogDbContext(optionsBuilder.Options);
        }
    }
}
