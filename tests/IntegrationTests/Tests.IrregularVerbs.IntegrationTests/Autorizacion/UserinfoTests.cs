using System.Net;
using System.Text.Json;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Autorizacion
{
    /// <summary>
    /// E2 RF-04: <c>/connect/userinfo</c> devuelve los datos de la cuenta del access token según sus scopes, y sus errores
    /// son un 401/403 con la cabecera <c>WWW-Authenticate</c> (RFC 6750).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class UserinfoTests(IrregularVerbsWebFactory factory)
    {
        private static async Task<JsonElement> LeerUserinfoAsync(HttpClient cliente)
        {
            var respuesta = await cliente.GetAsync("/connect/userinfo");
            string texto = await respuesta.Content.ReadAsStringAsync();

            Assert.True(HttpStatusCode.OK == respuesta.StatusCode, $"Se esperaba 200 y llegó {(int)respuesta.StatusCode}: {respuesta.Headers.WwwAuthenticate} {texto}");

            return JsonDocument.Parse(texto).RootElement.Clone();
        }

        private async Task<TokensOidc> TokensDeNuevaCuentaAsync(string scope, string email, params string[] roles)
        {
            await factory.CrearCuentaAsync(email, roles: roles);
            using var cliente = await factory.IniciarSesionAsync(email);

            return await cliente.ObtenerTokensAsync(factory, scope: scope);
        }

        [Fact]
        public async Task Con_los_scopes_email_profile_y_roles_devuelve_los_datos_de_la_cuenta()
        {
            string email = TestApp.EmailUnico("userinfo");
            TokensOidc tokens = await TokensDeNuevaCuentaAsync("openid profile email roles", email, nameof(Rol.Administrador));

            using var conBearer = factory.CrearClienteBearer(tokens.AccessToken);
            JsonElement cuerpo = await LeerUserinfoAsync(conBearer);

            Assert.Equal(tokens.Valores("sub").Single(), cuerpo.GetProperty("sub").GetString());
            Assert.Equal(email, cuerpo.GetProperty("email").GetString());
            Assert.True(cuerpo.GetProperty("email_verified").GetBoolean());
            Assert.Equal(email, cuerpo.GetProperty("preferred_username").GetString());
            Assert.Equal([nameof(Rol.Administrador)], cuerpo.GetProperty("role").EnumerateArray().Select(r => r.GetString()));
        }

        [Fact]
        public async Task Solo_con_el_scope_openid_devuelve_solo_el_sub()
        {
            TokensOidc tokens = await TokensDeNuevaCuentaAsync("openid", TestApp.EmailUnico("userinfo"), nameof(Rol.Administrador));

            using var conBearer = factory.CrearClienteBearer(tokens.AccessToken);
            JsonElement cuerpo = await LeerUserinfoAsync(conBearer);

            Assert.Equal(["sub"], cuerpo.EnumerateObject().Select(p => p.Name));
            Assert.Equal(tokens.Valores("sub").Single(), cuerpo.GetProperty("sub").GetString());
        }

        [Fact]
        public async Task Sin_token_responde_401_con_WWW_Authenticate()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/connect/userinfo");

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
            Assert.Contains(respuesta.Headers.WwwAuthenticate, h => h.Scheme == "Bearer");
        }

        [Fact]
        public async Task Con_un_token_sin_el_scope_openid_responde_403_insufficient_scope()
        {
            // Un token de client_credentials no tiene scope openid ni persona.
            string token = await factory.ObtenerTokenClientCredentialsAsync();
            using var conBearer = factory.CrearClienteBearer(token);

            var respuesta = await conBearer.GetAsync("/connect/userinfo");

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
            Assert.Contains(respuesta.Headers.WwwAuthenticate, h => h.Parameter?.Contains("insufficient_scope") == true);
        }
    }
}
