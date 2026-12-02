using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace IrregularVerbs.Infrastructure.Persistence
{
    /// <summary>
    /// Configuración de PostgreSQL común a <see cref="DBContext.DbContext"/> y <see cref="LogDBContext.LogDbContext"/>, en el
    /// runtime y en las herramientas de diseño (<c>dotnet ef</c>).
    /// </summary>
    /// <remarks>
    /// Las columnas de texto usan la collation de la base de datos (la de la imagen, <c>en_US.utf8</c>, determinista): distinguen
    /// mayúsculas, acentos y la ñ. Una búsqueda por texto que no deba distinguir mayúsculas MUST compararlo con <c>lower()</c>
    /// (<c>ToLower()</c> en LINQ, a ambos lados) o con <c>ILIKE</c> (<c>EF.Functions.ILike</c>). Identity ya busca por sus columnas
    /// normalizadas (<c>NormalizedEmail</c>, <c>NormalizedUserName</c>).
    /// </remarks>
    public static class ConfiguracionPostgreSql
    {
        /// <summary>Extensión de PostgreSQL de búsqueda vectorial (imagen <c>pgvector/pgvector</c>).</summary>
        public const string ExtensionVector = "vector";

        /// <summary>
        /// Tipo de las fechas locales del dominio y de los logs: equivale al <c>datetime</c> de SQL Server (sin zona horaria).
        /// </summary>
        public const string TipoFechaSinZona = "timestamp without time zone";

        /// <summary>
        /// Configura Npgsql: ensamblado de las migraciones, tabla de historial (si no es la de por defecto) y el tipo
        /// <c>vector</c> de pgvector.
        /// </summary>
        public static DbContextOptionsBuilder UsarPostgreSql(
            DbContextOptionsBuilder options,
            string? connectionString,
            string? tablaHistorialMigraciones = null)
        {
            options.UseNpgsql(
                connectionString,
                b =>
                {
                    b.MigrationsAssembly(typeof(ConfiguracionPostgreSql).Assembly.FullName);
                    if (tablaHistorialMigraciones is not null)
                    {
                        b.MigrationsHistoryTable(tablaHistorialMigraciones);
                    }

                    b.UseVector();
                });

            // Fix: suprimir falso positivo de EF Core al migrar a .NET 10
            options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));

            return options;
        }

        /// <summary>
        /// Declara en el modelo la extensión <c>vector</c> (EF la crea con <c>CREATE EXTENSION IF NOT EXISTS</c>, así que la
        /// pueden declarar los dos contextos).
        /// </summary>
        public static void DeclararExtensionVector(ModelBuilder builder)
            => builder.HasPostgresExtension(ExtensionVector);
    }

    /// <summary>
    /// Guarda una fecha tal cual, sin zona horaria, sea cual sea su <see cref="DateTimeKind"/> (como el <c>datetime</c> de SQL
    /// Server). Npgsql rechaza escribir una fecha <c>Utc</c> en una columna <see cref="ConfiguracionPostgreSql.TipoFechaSinZona"/>.
    /// </summary>
    public sealed class ConversorFechaSinZona() : ValueConverter<DateTime, DateTime>(
        fecha => DateTime.SpecifyKind(fecha, DateTimeKind.Unspecified),
        fecha => DateTime.SpecifyKind(fecha, DateTimeKind.Unspecified));
}
