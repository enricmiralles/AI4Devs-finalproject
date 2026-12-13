using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// E2 RF-02.4, E1 RF-22, E01-HU13: desactivar una cuenta, exigir o restablecer su contraseña (todo lo que renueva el sello de
    /// seguridad) y el bloqueo por intentos fallidos invalidan sus refresh tokens al instante y su cookie en la siguiente
    /// revalidación (1 minuto).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RevocacionSesionTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(int Id, HttpClient Sesion, TokensOidc Tokens)> PersonaConTokensAsync()
        {
            string email = TestApp.EmailUnico("revocacion");
            int id = await factory.CrearCuentaAsync(email);
            HttpClient sesion = await factory.IniciarSesionAsync(email);

            return (id, sesion, await sesion.ObtenerTokensAsync(factory));
        }

        private async Task<HttpClient> AdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-revocacion");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        /// <summary>Pide un token nuevo con el refresh token y devuelve el código HTTP y el <c>error</c> de OAuth, si lo hay.</summary>
        private async Task<(HttpStatusCode Estado, string? Error)> RenovarAsync(string refreshToken)
        {
            using var cliente = factory.CrearCliente();
            var respuesta = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = refreshToken,
            }));

            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());

            return (respuesta.StatusCode, json.RootElement.TryGetProperty("error", out var error) ? error.GetString() : null);
        }

        private static void AssertRechazado((HttpStatusCode Estado, string? Error) renovacion)
        {
            Assert.Equal(HttpStatusCode.BadRequest, renovacion.Estado);
            Assert.Equal("invalid_grant", renovacion.Error);
        }

        [Fact]
        public async Task Desactivar_la_cuenta_invalida_el_refresh_token_y_la_cookie()
        {
            var (id, sesion, tokens) = await PersonaConTokensAsync();
            using var admin = await AdministradorAsync();

            await (await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null)).LeerSinDatosAsync();

            AssertRechazado(await RenovarAsync(tokens.RefreshToken!));

            // La cookie cae en la siguiente revalidación del sello (1 minuto), no antes.
            Assert.Equal(HttpStatusCode.OK, (await sesion.GetAsync("/api/mi-cuenta")).StatusCode);

            DateTimeOffset ahora = factory.Reloj.GetUtcNow();
            try
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                Assert.Equal(HttpStatusCode.Unauthorized, (await sesion.GetAsync("/api/mi-cuenta")).StatusCode);
            }
            finally
            {
                factory.Reloj.SetUtcNow(ahora);
            }
        }

        [Fact]
        public async Task Exigir_el_cambio_de_contrasena_invalida_el_refresh_token()
        {
            var (id, _, tokens) = await PersonaConTokensAsync();
            using var admin = await AdministradorAsync();

            await (await admin.PostAsync($"/api/usuarios/{id}/cambio-password", null)).LeerSinDatosAsync();

            AssertRechazado(await RenovarAsync(tokens.RefreshToken!));
        }

        [Fact]
        public async Task Una_cuenta_bloqueada_por_intentos_fallidos_no_renueva_el_token()
        {
            var (id, _, tokens) = await PersonaConTokensAsync();

            // Bloqueo temporal como el de los intentos fallidos: no renueva el sello de seguridad.
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                UsuarioDominio cuenta = (await userManager.FindByIdAsync(id.ToString()))!;

                Assert.True((await userManager.SetLockoutEndDateAsync(cuenta, factory.Reloj.GetUtcNow().AddMinutes(15))).Succeeded);
            }

            AssertRechazado(await RenovarAsync(tokens.RefreshToken!));
        }

        [Fact]
        public async Task Sin_cambios_en_la_cuenta_el_refresh_token_sigue_valiendo()
        {
            var (_, _, tokens) = await PersonaConTokensAsync();

            TokensOidc renovados = await factory.RenovarTokensAsync(tokens.RefreshToken!);

            Assert.Equal(tokens.Valores("sub"), renovados.Valores("sub"));
            Assert.DoesNotContain(renovados.NombresClaims, n => n.Contains("SecurityStamp", StringComparison.OrdinalIgnoreCase));
        }
    }
}
