using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;
using Microsoft.Extensions.DependencyInjection;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace Tests.IrregularVerbs.IntegrationTests.Verbos
{
    /// <summary>
    /// Verbos inventados para los tests, que comparten la base de datos (y en ella el catálogo real): cada uno tiene un
    /// infinitivo único.
    /// </summary>
    internal static class VerbosDePrueba
    {
        /// <summary>Palabra única formada solo por letras.</summary>
        public static string Palabra(string prefijo = "zz")
            => prefijo + string.Concat(Guid.NewGuid().ToString("N").Select(c => (char)('a' + Convert.ToInt32(c.ToString(), 16))));

        public static Verbo Nuevo(string? infinitivo = null, params string[] traducciones) => new(
            new FormaVerbo(CampoVerbo.Infinitivo, infinitivo ?? Palabra()),
            new FormaVerbo(CampoVerbo.PasadoSimple, "was", "were", CombinacionPalabras.Ambas),
            new FormaVerbo(CampoVerbo.Participio, "learnt", "learned", CombinacionPalabras.Alternativas),
            traducciones.Length > 0 ? traducciones : ["coger", "agafar"],
            new DateTime(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc));

        public static async Task<int> GuardarAsync(this IrregularVerbsWebFactory factory, Verbo verbo)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            db.Verbos.Add(verbo);
            await db.SaveChangesAsync();

            return verbo.Id;
        }

        public static async Task SqlAsync(this IrregularVerbsWebFactory factory, FormattableString sql)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlAsync(db.Database, sql);
        }
    }
}
