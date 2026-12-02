using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Autorizacion
{
    /// <summary>
    /// specs/autorizacion: una política de claim sobre un request de prueba se cumple con la cookie y con un token Bearer,
    /// tanto si el claim está guardado en la cuenta como si lo calcula un proveedor; sin el claim y con un token de
    /// aplicación de servicio (<c>client_credentials</c>) el sistema responde 403.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class PoliticaDeClaimTests(IrregularVerbsWebFactory factory)
    {
        private const string Ruta = "/api/pruebas/autorizacion/departamento";

        private static async Task<string> ValorAsync(HttpClient cliente)
            => await (await cliente.GetAsync(Ruta)).LeerAsync<string>();

        [Fact]
        public async Task Claim_guardado_cumple_la_politica_con_cookie_y_con_bearer()
        {
            string email = TestApp.EmailUnico("politica");
            int id = await factory.CrearCuentaAsync(email);

            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

                Assert.True((await userManager.AddClaimAsync((await userManager.FindByIdAsync(id.ToString()))!,
                    new Claim(PoliticaDePrueba.TipoClaimDepartamento, "Ventas"))).Succeeded);
            }

            using var cookie = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await cookie.ObtenerTokensAsync(factory);
            using var bearer = factory.CrearClienteBearer(tokens.AccessToken);

            Assert.Equal("Ventas", await ValorAsync(cookie));
            Assert.Equal("Ventas", await ValorAsync(bearer));
        }

        [Fact]
        public async Task Claim_calculado_cumple_la_politica_con_cookie_y_con_bearer()
        {
            string email = TestApp.EmailUnico("politica");
            int id = await factory.CrearCuentaAsync(email);
            factory.ProveedorClaims.Fijar(id, new Claim(PoliticaDePrueba.TipoClaimDepartamento, "Compras"));

            using var cookie = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await cookie.ObtenerTokensAsync(factory);
            using var bearer = factory.CrearClienteBearer(tokens.AccessToken);

            Assert.Equal("Compras", await ValorAsync(cookie));
            Assert.Equal("Compras", await ValorAsync(bearer));
        }

        [Fact]
        public async Task Sin_el_claim_se_responde_403_con_cookie_y_con_bearer()
        {
            string email = TestApp.EmailUnico("politica");
            await factory.CrearCuentaAsync(email);

            using var cookie = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await cookie.ObtenerTokensAsync(factory);
            using var bearer = factory.CrearClienteBearer(tokens.AccessToken);

            Assert.Equal(HttpStatusCode.Forbidden, (await cookie.GetAsync(Ruta)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await bearer.GetAsync(Ruta)).StatusCode);
        }

        [Fact]
        public async Task Sin_sesion_se_responde_401()
        {
            using var anonimo = factory.CrearCliente();

            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync(Ruta)).StatusCode);
        }

        [Fact]
        public async Task Token_de_aplicacion_de_servicio_no_cumple_la_regla_y_se_responde_403_sin_error_interno()
        {
            using var servicio = factory.CrearClienteBearer(await factory.ObtenerTokenClientCredentialsAsync());

            Assert.Equal(HttpStatusCode.Forbidden, (await servicio.GetAsync(Ruta)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await servicio.GetAsync("/api/usuarios")).StatusCode);
        }
    }
}
