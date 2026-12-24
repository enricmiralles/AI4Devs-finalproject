using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace Tests.IrregularVerbs.IntegrationTests.Verbos
{
    /// <summary>El catálogo que deja la migración de datos en una instalación nueva (E02-HU09).</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CatalogoPrecargadoTests(IrregularVerbsWebFactory factory)
    {
        // Los demás tests comparten la base de datos: aquí solo cuentan los infinitivos del listado.
        private static readonly string[] Infinitivos =
            """
            arise awake be bear beat become begin bend bet bind bite bleed blow break bring build burst burn
            buy catch choose come cost creep cut deal dig do draw dream drink drive eat fall feed feel fight
            find fly forbid forecast forget forgive freeze get give go grow hang have hear hide hit hold hurt
            keep kneel know lay lead learn leave lend let lie light lose make mean meet mistake misunderstand
            overtake pay put read ride ring rise run say see sell send set sew shake shine shoot show shut sing
            sink sit sleep smell speak spell spend spill spin spoil spread spring spit stand steal stick sting
            strike swear sweep swim swing take teach tear tell think throw understand wake wear weep wet win
            write
            """.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        private async Task<List<Verbo>> CatalogoAsync()
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            List<Verbo> verbos = await db.Verbos.AsNoTracking().AsSplitQuery().ToListAsync();

            return verbos.Where(v => Infinitivos.Contains(v.Infinitivo.Palabra1)).ToList();
        }

        private async Task<Verbo> VerboAsync(string infinitivo)
            => Assert.Single(await CatalogoAsync(), v => v.Infinitivo.Palabra1 == infinitivo);

        [Fact]
        public async Task CA1_estan_todos_los_verbos_del_listado_y_activos()
        {
            List<Verbo> verbos = await CatalogoAsync();

            Assert.Equal(127, Infinitivos.Length);
            Assert.Equal(Infinitivos.Order(), verbos.Select(v => v.Infinitivo.Palabra1).Order());
            Assert.All(verbos, v => Assert.True(v.Activo));
        }

        [Fact]
        public async Task CA2_be_exige_las_dos_palabras_y_learn_admite_cualquiera()
        {
            FormaVerbo be = (await VerboAsync("be")).PasadoSimple;
            Verbo learn = await VerboAsync("learn");

            Assert.Equal(("was", "were", CombinacionPalabras.Ambas), (be.Palabra1, be.Palabra2, be.Combinacion));
            Assert.All(
                new[] { learn.PasadoSimple, learn.Participio },
                f => Assert.Equal(("learnt", "learned", CombinacionPalabras.Alternativas), (f.Palabra1, f.Palabra2, f.Combinacion)));
        }

        [Theory]
        [InlineData("swim", "nadar")]
        [InlineData("go", "anar")]
        [InlineData("begin", "començar")]
        [InlineData("bear", "naixer")]
        public async Task CA6_la_principal_es_la_primera_del_listado(string infinitivo, string esperada)
        {
            Assert.Equal(esperada, (await VerboAsync(infinitivo)).TraduccionPrincipal!.Texto);
        }

        [Fact]
        public async Task CA9_los_verbos_llevan_su_imagen_menos_los_que_no_la_tienen()
        {
            List<Verbo> verbos = await CatalogoAsync();

            Assert.Equal(
                ["lead", "lose", "overtake", "spoil"],
                verbos.Where(v => v.Imagen is null).Select(v => v.Infinitivo.Palabra1).Order());

            // El nombre del fichero es un identificador: no revela el verbo, y cada verbo tiene el suyo.
            List<string> imagenes = verbos.Where(v => v.Imagen is not null).Select(v => v.Imagen!).ToList();
            Assert.All(imagenes, imagen => Assert.Matches("^[0-9a-f]{32}\\.png$", imagen));
            Assert.Equal(imagenes.Count, imagenes.Distinct().Count());
        }

        [Fact]
        public async Task Las_traducciones_con_coma_se_separan_sin_repetir()
        {
            Verbo be = await VerboAsync("be");

            Assert.Equal(["ser", "estar", "ser o estar"], be.Traducciones.OrderBy(t => t.Id).Select(t => t.Texto));
        }

        [Fact]
        public async Task RN1_cada_verbo_cumple_las_reglas_del_dominio_y_tiene_una_sola_principal()
        {
            foreach (Verbo verbo in await CatalogoAsync())
            {
                Assert.Single(verbo.Traducciones, t => t.EsPrincipal);

                // El constructor lanza si algo incumple las reglas.
                var reconstruido = new Verbo(
                    Copia(verbo.Infinitivo),
                    Copia(verbo.PasadoSimple),
                    Copia(verbo.Participio),
                    verbo.Traducciones.OrderBy(t => t.Id).Select(t => t.Texto),
                    verbo.FechaModificacion);

                Assert.Equal(verbo.TraduccionPrincipal!.Texto, reconstruido.TraduccionPrincipal!.Texto);
            }

            static FormaVerbo Copia(FormaVerbo f) => new(f.Forma, f.Palabra1, f.Palabra2, f.Combinacion);
        }

        [Fact]
        public async Task R8_al_arrancar_otra_vez_el_catalogo_no_cambia()
        {
            static IEnumerable<(int, int, DateTime)> Huella(List<Verbo> verbos)
                => verbos.OrderBy(v => v.Id).Select(v => (v.Id, v.Traducciones.Count, v.FechaModificacion)).ToList();

            var antes = Huella(await CatalogoAsync());

            using var otraInstancia = factory.WithWebHostBuilder(_ => { });
            using var cliente = otraInstancia.CrearCliente();

            Assert.Equal(antes, Huella(await CatalogoAsync()));
        }
    }
}
