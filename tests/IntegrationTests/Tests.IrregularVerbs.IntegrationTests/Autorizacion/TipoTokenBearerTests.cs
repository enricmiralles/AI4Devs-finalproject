using System.Net;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Autorizacion
{
    /// <summary>
    /// E2 RF-07.3 / E2.7: el esquema Bearer solo acepta access tokens (cabecera <c>typ</c> <c>at+jwt</c>) con el scope
    /// <c>api</c>. Un ID token del mismo emisor, firmado con la misma clave, no sirve para llamar a la API.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class TipoTokenBearerTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Un_access_token_sirve_y_un_id_token_del_mismo_emisor_no()
        {
            string email = TestApp.EmailUnico("tipo-token");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);
            Assert.False(string.IsNullOrEmpty(tokens.IdToken));

            using var conAccessToken = factory.CrearClienteBearer(tokens.AccessToken);
            using var conIdToken = factory.CrearClienteBearer(tokens.IdToken!);

            Assert.Equal(HttpStatusCode.OK, (await conAccessToken.GetAsync("/api/mi-cuenta")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await conIdToken.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        [Fact]
        public async Task Un_access_token_sin_el_scope_api_no_sirve_para_la_API()
        {
            string email = TestApp.EmailUnico("sin-api");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory, scope: "openid profile email roles");

            using var conBearer = factory.CrearClienteBearer(tokens.AccessToken);

            Assert.Equal(HttpStatusCode.Unauthorized, (await conBearer.GetAsync("/api/mi-cuenta")).StatusCode);
        }
    }
}
