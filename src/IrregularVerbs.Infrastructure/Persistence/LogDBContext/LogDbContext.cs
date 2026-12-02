using Microsoft.EntityFrameworkCore;

namespace IrregularVerbs.Infrastructure.Persistence.LogDBContext
{
    /// <summary>
    /// Contexto independiente para los datos de trazabilidad: <c>MensajeLog</c>, <c>EstadisticaUso</c> y
    /// <c>LogPerformanceEntity</c>. Usa su propia cadena de conexión (<c>ConnectionStrings:LogConnection</c>,
    /// con <c>DefaultConnection</c> como valor por defecto), que puede apuntar a la misma base de datos que
    /// <see cref="DbContext"/> o a otra distinta.
    /// </summary>
    /// <remarks>
    /// No participa en las transacciones de <c>TransactionPipeline</c> (que solo abre transacción sobre
    /// <see cref="DbContext"/>): un log se conserva aunque la operación de negocio haga rollback.
    /// </remarks>
    public class LogDbContext : DbContext
    {
        /// <summary>
        /// Tabla de historial de migraciones propia, para que no choque con la de <see cref="DbContext"/>
        /// cuando ambos contextos comparten base de datos.
        /// </summary>
        public const string MigrationsHistoryTable = "__EFMigrationsHistory_Log";

        public LogDbContext(DbContextOptions<LogDbContext> options) : base(options)
        {
        }

        public DbSet<Domain.MensajesLog.MensajeLog> MensajesLog { get; set; }

        public DbSet<Domain.MensajesLog.EstadisticaUso> EstadisticaUso { get; set; }

        public DbSet<IrregularVerbs.Application.Behaviours.LogPerformance.LogPerformanceEntity> LogAcciones { get; set; }

        /// <summary>
        /// Configuración común de PostgreSQL para el runtime y para las herramientas de diseño (<c>dotnet ef</c>).
        /// </summary>
        public static DbContextOptionsBuilder ConfigurePostgreSql(DbContextOptionsBuilder options, string? connectionString)
            => ConfiguracionPostgreSql.UsarPostgreSql(options, connectionString, MigrationsHistoryTable);

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            // Todas las fechas de los logs son locales (TimeProvider.GetLocalNow): se guardan sin zona horaria.
            configurationBuilder.Properties<DateTime>()
                .HaveColumnType(ConfiguracionPostgreSql.TipoFechaSinZona)
                .HaveConversion<ConversorFechaSinZona>();
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // También aquí: LogConnection puede apuntar a otra base de datos.
            ConfiguracionPostgreSql.DeclararExtensionVector(builder);

            // Solo las configuraciones de este namespace; el resto pertenecen a DbContext.
            var configurationsNamespace = typeof(LogDbContext).Namespace + ".EntitiesConfiguration";
            builder.ApplyConfigurationsFromAssembly(
                typeof(LogDbContext).Assembly,
                t => t.Namespace == configurationsNamespace);
        }

        public async Task Initialize(CancellationToken cancellationToken)
        {
            var migracionesPendientes = await this.Database.GetPendingMigrationsAsync(cancellationToken);
            if (migracionesPendientes.Any())
            {
                await this.Database.MigrateAsync(cancellationToken);
            }
        }
    }
}
