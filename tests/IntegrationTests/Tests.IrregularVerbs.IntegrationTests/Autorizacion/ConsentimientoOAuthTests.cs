using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using Tests.IrregularVerbs.IntegrationTests.Support;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Tests.IrregularVerbs.IntegrationTests.Autorizacion
{
    /// <summary>
    /// Página de consentimiento de OAuth (<c>/Account/Consentimiento</c>, a la que redirige <c>AuthorizationController</c>): la ven los clientes con
    /// consentimiento explícito (con <c>ConsentType.Explicit</c>) la primera vez que piden unos scopes; la decisión aceptada
    /// queda como autorización permanente y no se vuelve a preguntar. Los clientes implícitos (<c>irregularverbs-wasm</c>) no la ven.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ConsentimientoOAuthTests(IrregularVerbsWebFactory factory)
    {
        private const string RedirectUri = "https://cliente-consentimiento.test/callback";

        /// <summary>Cliente público con consentimiento explícito y un nombre único para reconocerlo en la página.</summary>
        private async Task<(string ClientId, string Nombre)> RegistrarClienteAsync()
        {
            string clientId = $"cliente-consentimiento-{Guid.NewGuid():N}";
            string nombre = $"Cliente consentimiento {Guid.NewGuid():N}";

            using var scope = factory.Services.CreateScope();
            var aplicaciones = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
            await aplicaciones.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = clientId,
                DisplayName = nombre,
                ClientType = ClientTypes.Public,
                ConsentType = ConsentTypes.Explicit,
                RedirectUris = { new Uri(RedirectUri) },
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.Token,
                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.GrantTypes.RefreshToken,
                    Permissions.ResponseTypes.Code,
                    Permissions.Scopes.Email,
                    Permissions.Scopes.Profile,
                    Permissions.Scopes.Roles,
                    Permissions.Prefixes.Scope + Scopes.OpenId,
                    Permissions.Prefixes.Scope + Scopes.OfflineAccess,
                    Permissions.Prefixes.Scope + "api",
                },
                Requirements = { Requirements.Features.ProofKeyForCodeExchange },
            });

            return (clientId, nombre);
        }

        private async Task<HttpClient> SesionNuevaAsync()
        {
            string email = TestApp.EmailUnico("consentimiento");
            await factory.CrearCuentaAsync(email);

            return await factory.IniciarSesionAsync(email);
        }

        private static Task<HttpResponseMessage> AutorizarAsync(HttpClient sesion, string clientId, string scope, string? prompt = null) =>
            sesion.GetAsync("/connect/authorize?" + string.Join('&', new Dictionary<string, string?>
            {
                ["client_id"] = clientId,
                ["redirect_uri"] = RedirectUri,
                ["response_type"] = "code",
                ["scope"] = scope,
                ["code_challenge"] = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM",
                ["code_challenge_method"] = "S256",
                ["state"] = "abc",
                ["prompt"] = prompt,
            }.Where(p => p.Value is not null).Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value!)}")));

        private static string Parametro(HttpResponseMessage redireccion, string nombre) =>
            Uri.UnescapeDataString(Regex.Match(redireccion.Headers.Location?.OriginalString ?? "", $"[?&]{nombre}=([^&]+)").Groups[1].Value);

        [Fact]
        public async Task La_primera_vez_muestra_la_pagina_con_el_cliente_y_los_permisos_y_no_se_puede_enmarcar()
        {
            var (clientId, nombre) = await RegistrarClienteAsync();
            using var sesion = await SesionNuevaAsync();

            var respuesta = await sesion.AbrirConsentimientoAsync(await AutorizarAsync(sesion, clientId, "openid api offline_access"));

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            string html = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains(WebUtility.HtmlEncode(nombre), html);
            Assert.Contains("value=\"permitir\"", html);
            // Sin Accept-Language ni cookie de cultura, la página sale en español.
            string permisoApi = global::IrregularVerbs.Idioma.Recursos.Textos.ResourceManager.GetString(
                nameof(global::IrregularVerbs.Idioma.Recursos.Textos.ScopeApi), new System.Globalization.CultureInfo("es"))!;
            // Se compara con el HTML decodificado: el texto lleva tildes y Blazor las codifica distinto que WebUtility.
            Assert.Contains(permisoApi, WebUtility.HtmlDecode(html));
            Assert.Equal("DENY", respuesta.Headers.GetValues("X-Frame-Options").Single());
        }

        [Fact]
        public async Task Aceptado_devuelve_el_codigo_y_no_se_vuelve_a_preguntar_con_los_mismos_scopes()
        {
            var (clientId, _) = await RegistrarClienteAsync();
            using var sesion = await SesionNuevaAsync();

            var aceptado = await sesion.DecidirConsentimientoAsync(await AutorizarAsync(sesion, clientId, "openid api"), "permitir");

            Assert.Equal(HttpStatusCode.Redirect, aceptado.StatusCode);
            Assert.StartsWith(RedirectUri, aceptado.Headers.Location!.OriginalString);
            Assert.NotEmpty(Parametro(aceptado, "code"));

            var segunda = await AutorizarAsync(sesion, clientId, "openid api");

            Assert.Equal(HttpStatusCode.Redirect, segunda.StatusCode);
            Assert.NotEmpty(Parametro(segunda, "code"));
        }

        [Fact]
        public async Task Con_scopes_nuevos_vuelve_a_preguntar()
        {
            var (clientId, _) = await RegistrarClienteAsync();
            using var sesion = await SesionNuevaAsync();
            await sesion.DecidirConsentimientoAsync(await AutorizarAsync(sesion, clientId, "api"), "permitir");

            var conMas = await AutorizarAsync(sesion, clientId, "api email");

            Assert.True(TestApp.EsPaginaConsentimiento(conMas));
        }

        [Fact]
        public async Task Denegado_vuelve_al_cliente_con_access_denied()
        {
            var (clientId, _) = await RegistrarClienteAsync();
            using var sesion = await SesionNuevaAsync();

            var denegado = await sesion.DecidirConsentimientoAsync(await AutorizarAsync(sesion, clientId, "api"), "denegar");

            Assert.Equal(HttpStatusCode.Redirect, denegado.StatusCode);
            Assert.Equal("access_denied", Parametro(denegado, "error"));
            Assert.Empty(Parametro(denegado, "code"));
        }

        [Fact]
        public async Task La_pagina_con_un_token_alterado_no_muestra_el_formulario()
        {
            using var sesion = await SesionNuevaAsync();

            var respuesta = await sesion.GetAsync("/Account/Consentimiento?t=no-es-un-token");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.DoesNotContain("value=\"permitir\"", await respuesta.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task La_decision_sin_token_antifalsificacion_se_rechaza()
        {
            var (clientId, _) = await RegistrarClienteAsync();
            using var sesion = await SesionNuevaAsync();

            var respuesta = await sesion.PostAsync("/connect/authorize", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["redirect_uri"] = RedirectUri,
                ["response_type"] = "code",
                ["scope"] = "api",
                ["code_challenge"] = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM",
                ["code_challenge_method"] = "S256",
                ["consentimiento"] = "permitir",
            }));

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task Con_prompt_none_y_sin_consentimiento_responde_consent_required()
        {
            var (clientId, _) = await RegistrarClienteAsync();
            using var sesion = await SesionNuevaAsync();

            var respuesta = await AutorizarAsync(sesion, clientId, "api", prompt: "none");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal("consent_required", Parametro(respuesta, "error"));
        }

        [Fact]
        public async Task Un_cliente_implicito_no_ve_la_pagina_y_obtiene_el_codigo()
        {
            using var sesion = await SesionNuevaAsync();

            var tokens = await sesion.ObtenerTokensAsync(factory);

            Assert.False(string.IsNullOrEmpty(tokens.AccessToken));
        }
    }
}
