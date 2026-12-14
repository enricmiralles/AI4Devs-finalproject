using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using IrregularVerbs.DTO.Errores;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>Tokens obtenidos con el flujo authorization_code + PKCE del cliente WASM.</summary>
    public sealed record TokensOidc(string AccessToken, string? RefreshToken, JsonElement Payload, string? IdToken = null)
    {
        /// <summary>Valores del claim <c>role</c> del token de acceso (OpenIddict emite un string o una lista).</summary>
        public IReadOnlyList<string> Roles => Valores("role");

        /// <summary>Valores del claim del token de acceso (OpenIddict emite un string o una lista); vacío si no lo lleva.</summary>
        public IReadOnlyList<string> Valores(string nombre) => !Payload.TryGetProperty(nombre, out var claim)
            ? []
            : claim.ValueKind == JsonValueKind.Array
                ? claim.EnumerateArray().Select(r => r.GetString()!).ToList()
                : [claim.GetString()!];

        public bool TieneClaim(string nombre) => Payload.TryGetProperty(nombre, out _);

        /// <summary>Nombres de todos los claims del token de acceso.</summary>
        public IReadOnlyList<string> NombresClaims => Payload.EnumerateObject().Select(p => p.Name).ToList();
    }

    /// <summary>Utilidades para crear cuentas, iniciar sesión por el formulario real y llamar a la API desde los tests.</summary>
    public static class TestApp
    {
        public const string PasswordPorDefecto = "Prueba123";

        public static string EmailUnico(string prefijo) => $"{prefijo}.{Guid.NewGuid():N}@ejemplo.es";

        /// <summary>Cliente con cookies, sin seguir redirecciones y sobre HTTPS (OpenIddict solo acepta HTTPS).</summary>
        public static HttpClient CrearCliente(this WebApplicationFactory<Program> factory)
        {
            return factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true,
                BaseAddress = new Uri("https://localhost"),
            });
        }

        /// <summary>
        /// Crea una cuenta directamente con <c>UserManager</c> (los tests no pueden abrir un enlace de correo, así que la
        /// crean con el email ya confirmado salvo que se indique lo contrario).
        /// </summary>
        public static async Task<int> CrearCuentaAsync(
            this IrregularVerbsWebFactory factory,
            string email,
            string password = PasswordPorDefecto,
            bool emailConfirmado = true,
            string nombre = "",
            params string[] roles)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            var usuario = new UsuarioDominio(email, email, DateTime.UtcNow, nombre, null)
            {
                EmailConfirmed = emailConfirmado,
            };

            Comprobar(await userManager.CreateAsync(usuario, password), $"crear la cuenta {email}");

            if (roles.Length > 0)
            {
                Comprobar(await userManager.AddToRolesAsync(usuario, roles), $"asignar roles a {email}");
            }

            return usuario.Id;
        }

        /// <summary>
        /// Intenta iniciar sesión con el formulario /Account/Login. True si la app responde con la redirección de éxito; las
        /// redirecciones a otras páginas de cuenta (verificación en dos pasos, correo sin confirmar, cuenta bloqueada) no lo son.
        /// </summary>
        public static async Task<bool> IntentarIniciarSesionAsync(this HttpClient cliente, string email, string password = PasswordPorDefecto)
        {
            var respuestaFormulario = await EnviarFormularioAsync(cliente, "/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
            });

            return respuestaFormulario.StatusCode == HttpStatusCode.Redirect
                && !(respuestaFormulario.Headers.Location?.OriginalString.Contains("Account/", StringComparison.OrdinalIgnoreCase) ?? false);
        }

        public static async Task<HttpClient> IniciarSesionAsync(this IrregularVerbsWebFactory factory, string email, string password = PasswordPorDefecto)
        {
            var cliente = factory.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync(email, password), $"No se pudo iniciar sesión con {email}");

            return cliente;
        }

        /// <summary>GET del formulario (para el token antifalsificación y las cookies) y POST de sus campos más los indicados.</summary>
        public static async Task<HttpResponseMessage> EnviarFormularioAsync(this HttpClient cliente, string ruta, Dictionary<string, string> campos)
        {
            var pagina = await cliente.GetAsync(ruta);
            var html = await pagina.Content.ReadAsStringAsync();

            var formulario = new Dictionary<string, string>();

            foreach (Match m in Regex.Matches(html, "<input[^>]*type=\"hidden\"[^>]*>"))
            {
                string nombre = Regex.Match(m.Value, "name=\"([^\"]*)\"").Groups[1].Value;
                string valor = Regex.Match(m.Value, "value=\"([^\"]*)\"").Groups[1].Value;

                if (nombre.Length > 0)
                {
                    formulario[nombre] = WebUtility.HtmlDecode(valor);
                }
            }

            foreach (var campo in campos)
            {
                formulario[campo.Key] = campo.Value;
            }

            return await cliente.PostAsync(ruta, new FormUrlEncodedContent(formulario));
        }

        /// <summary>
        /// Abre el enlace de confirmación del correo y pulsa su botón (E01-HU17 R5): abrirlo solo (<c>GET</c>) no confirma. Devuelve
        /// la respuesta de pulsar el botón.
        /// </summary>
        public static Task<HttpResponseMessage> ConfirmarCorreoAsync(this HttpClient cliente, string enlace)
            => cliente.EnviarFormularioAsync(enlace, []);

        /// <summary>Respuesta 400 de la API: comprueba el envoltorio y el tipo de error y devuelve el error controlado.</summary>
        public static async Task<RespuestaPeticionInvalida> LeerPeticionInvalidaAsync(this HttpResponseMessage respuesta)
        {
            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);

            var cuerpo = await respuesta.Content.ReadFromJsonAsync<RespuestaApi>();

            Assert.NotNull(cuerpo);
            Assert.False(cuerpo.Success);
            Assert.False(string.IsNullOrWhiteSpace(cuerpo.RequestId));

            return Assert.IsType<RespuestaPeticionInvalida>(cuerpo.Error);
        }

        /// <summary>
        /// Fija los perfiles de una cuenta con la edición de la cuenta (<c>PUT /api/usuarios/{id}</c>): lee antes los datos actuales de la
        /// cuenta (correo, nombre y apellidos) para reenviarlos sin cambios y así solo cambian los perfiles (si la cuenta de prueba no tiene nombre o apellidos, que son obligatorios, envía unos de relleno). Con una cuenta que no existe
        /// envía datos de relleno, para que la API responda como ante cualquier cuenta inexistente.
        /// </summary>
        public static async Task<HttpResponseMessage> EditarPerfilesAsync(HttpClient admin, int idUsuario, params string[] roles)
        {
            var listado = await admin.GetAsync("/api/usuarios");
            var cuenta = listado.IsSuccessStatusCode
                ? (await listado.LeerAsync<AdministracionUsuariosDTO>()).Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario)
                : null;

            return await admin.PutAsJsonAsync($"/api/usuarios/{idUsuario}", new EditarUsuarioRequest
            {
                Email = cuenta?.Email ?? "inexistente@ejemplo.es",
                Nombre = string.IsNullOrWhiteSpace(cuenta?.Nombre) ? "Nombre" : cuenta.Nombre,
                Apellidos = string.IsNullOrWhiteSpace(cuenta?.Apellidos) ? "Apellidos" : cuenta.Apellidos,
                Roles = roles.ToList(),
            });
        }

        /// <summary>Respuesta correcta de la API con datos: comprueba el envoltorio y devuelve <c>data</c>.</summary>
        public static async Task<T> LeerAsync<T>(this HttpResponseMessage respuesta)
        {
            Assert.True(respuesta.IsSuccessStatusCode, $"Se esperaba éxito y llegó {(int)respuesta.StatusCode}: {await respuesta.Content.ReadAsStringAsync()}");

            var cuerpo = await respuesta.Content.ReadFromJsonAsync<RespuestaApi<T>>();

            Assert.NotNull(cuerpo);
            Assert.True(cuerpo.Success);
            Assert.False(string.IsNullOrWhiteSpace(cuerpo.RequestId));
            Assert.Null(cuerpo.Error);

            return Assert.IsAssignableFrom<T>(cuerpo.Data);
        }

        /// <summary>Respuesta correcta de la API sin datos (200): comprueba el envoltorio y devuelve su <c>requestId</c>.</summary>
        public static async Task<string> LeerSinDatosAsync(this HttpResponseMessage respuesta)
        {
            string texto = await respuesta.Content.ReadAsStringAsync();

            Assert.True(HttpStatusCode.OK == respuesta.StatusCode, $"Se esperaba 200 y llegó {(int)respuesta.StatusCode}: {texto}");

            var cuerpo = JsonSerializer.Deserialize<RespuestaApi>(texto, JsonSerializerOptions.Web);

            Assert.NotNull(cuerpo);
            Assert.True(cuerpo.Success);
            Assert.False(string.IsNullOrWhiteSpace(cuerpo.RequestId));
            Assert.Null(cuerpo.Error);
            Assert.False(JsonDocument.Parse(texto).RootElement.TryGetProperty("data", out _), "Una respuesta sin datos no lleva `data`");

            return cuerpo.RequestId!;
        }

        /// <summary>
        /// Base de las URI de redirección de <c>irregularverbs-wasm</c>: <c>Server:ClientBaseURL</c> o, si no está informada, la
        /// dirección pública de la app (como <c>UrlsServidor.Cliente</c>).
        /// </summary>
        public static string UrlCliente(this IrregularVerbsWebFactory factory)
        {
            var configuracion = factory.Services.GetRequiredService<IConfiguration>();
            string? cliente = configuracion["Server:ClientBaseURL"];

            return string.IsNullOrWhiteSpace(cliente) ? configuracion["Server:BaseURL"]! : cliente;
        }

        /// <summary>
        /// Flujo authorization_code + PKCE con una sesión de cookie ya iniciada. Por defecto, con el cliente "irregularverbs-wasm"
        /// y los scopes <c>openid profile email roles offline_access api</c> (el scope <c>api</c> lo exige la API con Bearer).
        /// </summary>
        public static async Task<TokensOidc> ObtenerTokensAsync(this HttpClient clienteConSesion, IrregularVerbsWebFactory factory,
            string clientId = "irregularverbs-wasm", string? redirectUri = null,
            string scope = "openid profile email roles offline_access api")
        {
            if (redirectUri is null)
            {
                string urlCliente = factory.UrlCliente();
                redirectUri = $"{urlCliente}/authentication/login-callback";
            }

            string verifier = Base64Url(RandomNumberGenerator.GetBytes(32));
            string challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));

            string consulta = $"client_id={Uri.EscapeDataString(clientId)}&redirect_uri={Uri.EscapeDataString(redirectUri)}&response_type=code"
                + $"&scope={Uri.EscapeDataString(scope)}"
                + $"&code_challenge={challenge}&code_challenge_method=S256&state=abc";

            var autorizacion = await clienteConSesion.GetAsync($"/connect/authorize?{consulta}");

            // Cliente con consentimiento explícito: se acepta la página, como haría la persona.
            if (EsPaginaConsentimiento(autorizacion))
            {
                autorizacion = await clienteConSesion.DecidirConsentimientoAsync(autorizacion, "permitir");
            }
            string? ubicacion = autorizacion.Headers.Location?.OriginalString;
            string? code = ubicacion is null ? null : Regex.Match(ubicacion, "[?&]code=([^&]+)").Groups[1].Value;

            Assert.False(string.IsNullOrEmpty(code), $"/connect/authorize no devolvió un code: {(int)autorizacion.StatusCode} {ubicacion}");

            return await PedirTokensAsync(clienteConSesion, new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["client_id"] = clientId,
                ["code"] = Uri.UnescapeDataString(code!),
                ["redirect_uri"] = redirectUri,
                ["code_verifier"] = verifier,
            });
        }

        /// <summary>True si <c>/connect/authorize</c> ha redirigido a la página de consentimiento (<c>/Account/Consentimiento</c>).</summary>
        public static bool EsPaginaConsentimiento(HttpResponseMessage autorizacion) =>
            autorizacion.StatusCode == HttpStatusCode.Redirect
            && (autorizacion.Headers.Location?.OriginalString.Contains("Account/Consentimiento", StringComparison.Ordinal) ?? false);

        /// <summary>Abre la página de consentimiento a la que ha redirigido <c>/connect/authorize</c>.</summary>
        public static async Task<HttpResponseMessage> AbrirConsentimientoAsync(this HttpClient clienteConSesion, HttpResponseMessage autorizacion)
        {
            Assert.True(EsPaginaConsentimiento(autorizacion), $"/connect/authorize no llevó a la página de consentimiento: {(int)autorizacion.StatusCode} {autorizacion.Headers.Location}");

            return await clienteConSesion.GetAsync(autorizacion.Headers.Location);
        }

        /// <summary>
        /// Abre la página de consentimiento a la que llevó <c>/connect/authorize</c> y envía su formulario: los campos ocultos
        /// (la petición de autorización y el token antifalsificación) más la decisión (<c>permitir</c> o <c>denegar</c>).
        /// </summary>
        public static async Task<HttpResponseMessage> DecidirConsentimientoAsync(this HttpClient clienteConSesion, HttpResponseMessage autorizacion, string decision)
        {
            var pagina = await clienteConSesion.AbrirConsentimientoAsync(autorizacion);
            string html = await pagina.Content.ReadAsStringAsync();
            Assert.Contains("value=\"permitir\"", html);

            var campos = new List<KeyValuePair<string, string>>();
            foreach (Match m in Regex.Matches(html, "<input[^>]*type=\"hidden\"[^>]*>"))
            {
                string nombre = Regex.Match(m.Value, "name=\"([^\"]*)\"").Groups[1].Value;
                string valor = Regex.Match(m.Value, "value=\"([^\"]*)\"").Groups[1].Value;
                campos.Add(new(WebUtility.HtmlDecode(nombre), WebUtility.HtmlDecode(valor)));
            }

            campos.Add(new("consentimiento", decision));

            return await clienteConSesion.PostAsync("/connect/authorize", new FormUrlEncodedContent(campos));
        }

        /// <summary>Renueva un token con su refresh_token (no necesita la cookie).</summary>
        public static async Task<TokensOidc> RenovarTokensAsync(this IrregularVerbsWebFactory factory, string refreshToken, string clientId = "irregularverbs-wasm")
        {
            using var cliente = factory.CrearCliente();

            return await PedirTokensAsync(cliente, new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = clientId,
                ["refresh_token"] = refreshToken,
            });
        }

        /// <summary>Cliente HTTPS que se autentica con un token Bearer (sin cookies de sesión).</summary>
        public static HttpClient CrearClienteBearer(this IrregularVerbsWebFactory factory, string accessToken)
        {
            HttpClient cliente = factory.CrearCliente();
            cliente.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            return cliente;
        }

        /// <summary>
        /// Token de acceso de una aplicación de servicio (<c>client_credentials</c>): está autenticado pero no hay persona,
        /// así que no lleva roles ni datos de persona.
        /// </summary>
        public static async Task<string> ObtenerTokenClientCredentialsAsync(this IrregularVerbsWebFactory factory)
        {
            const string clientId = "servicio-pruebas";
            const string clientSecret = "secreto-de-pruebas";

            using (var scope = factory.Services.CreateScope())
            {
                var aplicaciones = scope.ServiceProvider.GetRequiredService<OpenIddict.Abstractions.IOpenIddictApplicationManager>();

                if (await aplicaciones.FindByClientIdAsync(clientId) is null)
                {
                    await aplicaciones.CreateAsync(new OpenIddict.Abstractions.OpenIddictApplicationDescriptor
                    {
                        ClientId = clientId,
                        ClientSecret = clientSecret,
                        ClientType = OpenIddict.Abstractions.OpenIddictConstants.ClientTypes.Confidential,
                        Permissions =
                        {
                            OpenIddict.Abstractions.OpenIddictConstants.Permissions.Endpoints.Token,
                            OpenIddict.Abstractions.OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                            OpenIddict.Abstractions.OpenIddictConstants.Permissions.Prefixes.Scope + "api",
                        },
                    });
                }
            }

            using var cliente = factory.CrearCliente();

            TokensOidc tokens = await PedirTokensAsync(cliente, new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["scope"] = "api",
            });

            return tokens.AccessToken;
        }

        private static async Task<TokensOidc> PedirTokensAsync(HttpClient cliente, Dictionary<string, string> campos)
        {
            var respuesta = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(campos));
            string cuerpo = await respuesta.Content.ReadAsStringAsync();

            Assert.True(respuesta.IsSuccessStatusCode, $"/connect/token devolvió {(int)respuesta.StatusCode}: {cuerpo}");

            using var json = JsonDocument.Parse(cuerpo);
            string accessToken = json.RootElement.GetProperty("access_token").GetString()!;
            string? refreshToken = json.RootElement.TryGetProperty("refresh_token", out var r) ? r.GetString() : null;
            string? idToken = json.RootElement.TryGetProperty("id_token", out var i) ? i.GetString() : null;

            return new TokensOidc(accessToken, refreshToken, DecodificarPayload(accessToken), idToken);
        }

        private static JsonElement DecodificarPayload(string jwt)
        {
            string payload = jwt.Split('.')[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            using var documento = JsonDocument.Parse(Convert.FromBase64String(payload));

            return documento.RootElement.Clone();
        }

        private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        private static void Comprobar(IdentityResult resultado, string accion)
        {
            Assert.True(resultado.Succeeded, $"No se pudo {accion}: {string.Join("; ", resultado.Errors.Select(e => e.Description))}");
        }
    }
}
