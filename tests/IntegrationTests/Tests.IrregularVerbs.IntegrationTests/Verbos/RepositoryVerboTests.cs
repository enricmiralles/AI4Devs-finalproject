using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Verbos;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.IrregularVerbs.IntegrationTests.Verbos
{
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RepositoryVerboTests(IrregularVerbsWebFactory factory)
    {
        private async Task<List<Verbo>> ConRepositorioAsync(Func<IRepositoryVerbo, Task<List<Verbo>>> consulta)
        {
            using var scope = factory.Services.CreateScope();

            return await consulta(scope.ServiceProvider.GetRequiredService<IRepositoryVerbo>());
        }

        private Task<List<Verbo>> PorIdsAsync(params int[] ids)
            => ConRepositorioAsync(r => r.ListarPorIdsAsync(ids, CancellationToken.None));

        [Fact]
        public async Task ListarActivos_excluye_los_inactivos_y_ordena_por_el_infinitivo()
        {
            string prefijo = VerbosDePrueba.Palabra();
            int segundo = await factory.GuardarAsync(VerbosDePrueba.Nuevo(prefijo + "b"));
            int primero = await factory.GuardarAsync(VerbosDePrueba.Nuevo(prefijo + "a"));
            int inactivo = await factory.GuardarAsync(VerbosDePrueba.Nuevo(prefijo + "c"));
            await factory.SqlAsync($"UPDATE \"Verbos\" SET \"Activo\" = FALSE WHERE \"Id\" = {inactivo}");

            List<Verbo> activos = await ConRepositorioAsync(r => r.ListarActivosAsync(CancellationToken.None));

            Assert.Equal([primero, segundo], activos.Where(v => v.Infinitivo.Palabra1.StartsWith(prefijo)).Select(v => v.Id));
        }

        [Fact]
        public async Task ListarPorIds_incluye_los_inactivos_e_ignora_los_inexistentes()
        {
            int id = await factory.GuardarAsync(VerbosDePrueba.Nuevo());
            await factory.SqlAsync($"UPDATE \"Verbos\" SET \"Activo\" = FALSE WHERE \"Id\" = {id}");

            Verbo verbo = Assert.Single(await PorIdsAsync(id, int.MaxValue));

            Assert.Equal(id, verbo.Id);
            Assert.False(verbo.Activo);
        }

        [Fact]
        public async Task CA7_un_verbo_corregido_por_sql_sigue_teniendo_el_mismo_id()
        {
            int id = await factory.GuardarAsync(VerbosDePrueba.Nuevo(null, "nadra"));
            string corregido = VerbosDePrueba.Palabra();

            await factory.SqlAsync($"UPDATE \"FormasVerbo\" SET \"Palabra1\" = {corregido} WHERE \"VerboId\" = {id} AND \"Forma\" = 1");
            await factory.SqlAsync($"UPDATE \"TraduccionesVerbo\" SET \"Texto\" = 'nadar' WHERE \"VerboId\" = {id}");

            Verbo verbo = Assert.Single(await PorIdsAsync(id));
            Assert.Equal(id, verbo.Id);
            Assert.Equal(corregido, verbo.Infinitivo.Palabra1);
            Assert.Equal("nadar", verbo.TraduccionPrincipal!.Texto);
        }

        [Fact]
        public async Task CA10_sin_ninguna_marcada_la_principal_es_la_de_menor_id()
        {
            int id = await factory.GuardarAsync(VerbosDePrueba.Nuevo(null, "coger", "agafar"));
            await factory.SqlAsync($"UPDATE \"TraduccionesVerbo\" SET \"EsPrincipal\" = FALSE WHERE \"VerboId\" = {id}");

            Verbo verbo = Assert.Single(await PorIdsAsync(id));

            Assert.Equal(verbo.Traducciones.MinBy(t => t.Id)!.Texto, verbo.TraduccionPrincipal!.Texto);
            Assert.Equal("coger", verbo.TraduccionPrincipal.Texto);
        }
    }
}
