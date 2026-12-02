using IrregularVerbs.Infrastructure.Persistence;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;
using Microsoft.EntityFrameworkCore;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests
{
    /// <summary>
    /// IrregularVerbs mínima: valida que la app arranca contra un PostgreSQL real y que las migraciones se aplican.
    /// Requiere Docker en ejecución.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class SmokeTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task La_aplicacion_arranca_y_expone_el_discovery_document_OIDC()
        {
            // OpenIddict solo acepta peticiones HTTPS.
            using var client = factory.CrearCliente();

            var response = await client.GetAsync("/.well-known/openid-configuration");

            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task Las_migraciones_estan_aplicadas_en_la_base_de_datos()
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();

            var pendientes = await db.Database.GetPendingMigrationsAsync();

            Assert.True(await db.Database.CanConnectAsync());
            Assert.Empty(pendientes);
        }

        [Fact]
        public async Task Las_migraciones_del_contexto_de_logs_estan_aplicadas()
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LogDbContext>();

            var pendientes = await db.Database.GetPendingMigrationsAsync();

            Assert.True(await db.Database.CanConnectAsync());
            Assert.Empty(pendientes);
            Assert.Empty(await db.MensajesLog.Where(m => m.Id < 0).ToListAsync());
        }
    }
}
