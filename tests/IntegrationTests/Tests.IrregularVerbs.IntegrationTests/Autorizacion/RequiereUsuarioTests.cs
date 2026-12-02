using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using IrregularVerbs.DTO.Usuarios;
using Tests.IrregularVerbs.IntegrationTests.Support;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Tests.IrregularVerbs.IntegrationTests.Autorizacion
{
    /// <summary>
    /// E2 RF-07.5: los requests con <c>[RequiereUsuario]</c> exigen una persona con cuenta. La sesión de una aplicación
    /// (token de <c>client_credentials</c>) recibe 403, también si su nombre coincide con el de una cuenta.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RequiereUsuarioTests(IrregularVerbsWebFactory factory)
    {
        /// <summary>Aplicación de servicio cuyo nombre visible es el indicado y su token de <c>client_credentials</c>.</summary>
        private async Task<string> TokenDeAplicacionAsync(string nombreVisible)
        {
            string clientId = $"servicio-{Guid.NewGuid():N}";
            const string clientSecret = "secreto-de-pruebas";

            using (var scope = factory.Services.CreateScope())
            {
                var aplicaciones = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

                await aplicaciones.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret,
                    DisplayName = nombreVisible,
                    ClientType = ClientTypes.Confidential,
                    Permissions = { Permissions.Endpoints.Token, Permissions.GrantTypes.ClientCredentials, Permissions.Prefixes.Scope + "api" },
                });
            }

            using var cliente = factory.CrearCliente();
            var respuesta = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["scope"] = "api",
            }));
            string cuerpo = await respuesta.Content.ReadAsStringAsync();

            Assert.True(respuesta.IsSuccessStatusCode, $"/connect/token devolvió {(int)respuesta.StatusCode}: {cuerpo}");

            return JsonDocument.Parse(cuerpo).RootElement.GetProperty("access_token").GetString()!;
        }

        [Fact]
        public async Task Token_de_aplicacion_recibe_403_en_los_endpoints_que_requieren_usuario()
        {
            using var servicio = factory.CrearClienteBearer(await factory.ObtenerTokenClientCredentialsAsync());

            Assert.Equal(HttpStatusCode.Forbidden, (await servicio.GetAsync("/api/mi-cuenta")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await servicio.GetAsync("/api/tareas")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await servicio.GetAsync("/api/clientes")).StatusCode);
        }

        [Fact]
        public async Task Token_de_aplicacion_con_el_nombre_de_una_cuenta_no_actua_como_esa_persona()
        {
            string email = TestApp.EmailUnico("suplantada");
            await factory.CrearCuentaAsync(email);

            using var servicio = factory.CrearClienteBearer(await TokenDeAplicacionAsync(email));

            Assert.Equal(HttpStatusCode.Forbidden, (await servicio.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        [Fact]
        public async Task Token_de_una_persona_accede_a_su_cuenta()
        {
            string email = TestApp.EmailUnico("persona");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);

            using var conBearer = factory.CrearClienteBearer(tokens.AccessToken);
            MiCuentaDTO cuenta = await (await conBearer.GetAsync("/api/mi-cuenta")).LeerAsync<MiCuentaDTO>();

            Assert.Equal(email, cuenta.Email);
        }
    }
}
