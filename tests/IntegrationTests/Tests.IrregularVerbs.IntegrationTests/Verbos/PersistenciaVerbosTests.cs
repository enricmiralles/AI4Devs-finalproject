using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace Tests.IrregularVerbs.IntegrationTests.Verbos
{
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class PersistenciaVerbosTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Guarda_y_lee_un_verbo_con_sus_formas_y_traducciones()
        {
            string infinitivo = VerbosDePrueba.Palabra();
            int id = await factory.GuardarAsync(VerbosDePrueba.Nuevo(infinitivo, "col·locar", "poner"));

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            Verbo verbo = await db.Verbos.AsNoTracking().SingleAsync(v => v.Id == id);

            Assert.True(verbo.Activo);
            Assert.Equal((infinitivo, null, CombinacionPalabras.Una), (verbo.Infinitivo.Palabra1, verbo.Infinitivo.Palabra2, verbo.Infinitivo.Combinacion));
            Assert.Equal(("was", "were", CombinacionPalabras.Ambas), (verbo.PasadoSimple.Palabra1, verbo.PasadoSimple.Palabra2, verbo.PasadoSimple.Combinacion));
            Assert.Equal(("learnt", "learned", CombinacionPalabras.Alternativas), (verbo.Participio.Palabra1, verbo.Participio.Palabra2, verbo.Participio.Combinacion));
            Assert.Equal("col·locar", verbo.TraduccionPrincipal!.Texto);
            Assert.Equal("col·locar", Assert.Single(verbo.Traducciones, t => t.EsPrincipal).Texto);
            Assert.Equal(2, verbo.Traducciones.Count);
        }

        [Fact]
        public async Task La_base_de_datos_rechaza_un_infinitivo_repetido_con_otras_mayusculas()
        {
            string infinitivo = VerbosDePrueba.Palabra();
            await factory.GuardarAsync(VerbosDePrueba.Nuevo(infinitivo));

            var error = await Assert.ThrowsAsync<DbUpdateException>(
                () => factory.GuardarAsync(VerbosDePrueba.Nuevo(infinitivo.ToUpperInvariant())));

            Assert.Equal(PostgresErrorCodes.UniqueViolation, ((PostgresException)error.InnerException!).SqlState);
        }

        [Fact]
        public async Task La_base_de_datos_rechaza_una_traduccion_repetida_en_el_mismo_verbo()
        {
            int id = await factory.GuardarAsync(VerbosDePrueba.Nuevo(null, "nadar"));

            var error = await Assert.ThrowsAsync<PostgresException>(() => factory.SqlAsync(
                $"INSERT INTO \"TraduccionesVerbo\" (\"VerboId\", \"Texto\") VALUES ({id}, 'NADAR')"));

            Assert.Equal(PostgresErrorCodes.UniqueViolation, error.SqlState);
        }

        [Fact]
        public async Task La_base_de_datos_rechaza_una_segunda_traduccion_principal()
        {
            int id = await factory.GuardarAsync(VerbosDePrueba.Nuevo(null, "nadar", "nedar"));

            var error = await Assert.ThrowsAsync<PostgresException>(() => factory.SqlAsync(
                $"UPDATE \"TraduccionesVerbo\" SET \"EsPrincipal\" = TRUE WHERE \"VerboId\" = {id} AND \"Texto\" = 'nedar'"));

            Assert.Equal(PostgresErrorCodes.UniqueViolation, error.SqlState);
        }

        [Theory]
        [InlineData(1, "otra")]
        [InlineData(2, null)]
        public async Task La_base_de_datos_exige_la_segunda_palabra_segun_la_combinacion(short combinacion, string? segunda)
        {
            int id = await factory.GuardarAsync(VerbosDePrueba.Nuevo());

            var error = await Assert.ThrowsAsync<PostgresException>(() => factory.SqlAsync(
                $"UPDATE \"FormasVerbo\" SET \"Combinacion\" = {combinacion}, \"Palabra2\" = {segunda} WHERE \"VerboId\" = {id} AND \"Forma\" = 2"));

            Assert.Equal(PostgresErrorCodes.CheckViolation, error.SqlState);
        }
    }
}
