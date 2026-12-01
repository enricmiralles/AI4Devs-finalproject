using System.Net.Http.Json;
using System.Security.Claims;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Autorizacion
{
    /// <summary>
    /// specs/autorizacion: datos de la persona (claims) guardados en la cuenta (<c>AspNetUserClaims</c>) o calculados por un
    /// <c>IProveedorClaimsUsuario</c>, en la cookie y en los tokens, y descarte de los tipos reservados.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ClaimsPersonaTests(IrregularVerbsWebFactory factory)
    {
        private const string Tipo = PoliticaDePrueba.TipoClaimDepartamento;

        private static async Task<List<ClaimDePrueba>> ClaimsDeLaSesionAsync(HttpClient cliente)
            => await (await cliente.GetAsync("/api/pruebas/autorizacion/claims")).LeerAsync<List<ClaimDePrueba>>();

        private async Task<(int Id, string Email)> NuevaCuentaAsync(params string[] roles)
        {
            string email = TestApp.EmailUnico("claims");

            return (await factory.CrearCuentaAsync(email, roles: roles), email);
        }

        private async Task AnadirClaimGuardadoAsync(int id, Claim claim)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            UsuarioDominio cuenta = (await userManager.FindByIdAsync(id.ToString()))!;

            Assert.True((await userManager.AddClaimAsync(cuenta, claim)).Succeeded);
        }

        private async Task QuitarClaimGuardadoAsync(int id, Claim claim)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            UsuarioDominio cuenta = (await userManager.FindByIdAsync(id.ToString()))!;

            Assert.True((await userManager.RemoveClaimAsync(cuenta, claim)).Succeeded);
        }

        // ---- Calculados por un proveedor ----

        [Fact]
        public async Task Claim_calculado_esta_en_la_cookie_en_el_token_y_en_el_token_renovado_con_el_valor_nuevo()
        {
            var (id, email) = await NuevaCuentaAsync();
            factory.ProveedorClaims.Fijar(id, new Claim(Tipo, "A"));

            using var cliente = await factory.IniciarSesionAsync(email);

            Assert.Contains(new ClaimDePrueba(Tipo, "A"), await ClaimsDeLaSesionAsync(cliente));

            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory);

            Assert.Equal(["A"], tokens.Valores(Tipo));

            factory.ProveedorClaims.Fijar(id, new Claim(Tipo, "B"));
            TokensOidc renovados = await factory.RenovarTokensAsync(tokens.RefreshToken!);

            Assert.Equal(["B"], renovados.Valores(Tipo));
        }

        [Fact]
        public async Task Claim_calculado_desaparece_del_token_renovado_si_el_proveedor_deja_de_emitirlo()
        {
            var (id, email) = await NuevaCuentaAsync();
            factory.ProveedorClaims.Fijar(id, new Claim(Tipo, "A"));

            using var cliente = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory);

            Assert.Equal(["A"], tokens.Valores(Tipo));

            factory.ProveedorClaims.Quitar(id);
            TokensOidc renovados = await factory.RenovarTokensAsync(tokens.RefreshToken!);

            Assert.False(renovados.TieneClaim(Tipo));
        }

        [Fact]
        public async Task El_renovado_conserva_los_scopes_y_los_roles_aunque_se_reconstruya_la_identidad()
        {
            var (id, email) = await NuevaCuentaAsync(nameof(Rol.Administrador));
            factory.ProveedorClaims.Fijar(id, new Claim(Tipo, "A"));

            using var cliente = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory);
            TokensOidc renovados = await factory.RenovarTokensAsync(tokens.RefreshToken!);

            Assert.Equal(tokens.Valores("scope").Order(), renovados.Valores("scope").Order());
            Assert.Equal([nameof(Rol.Administrador)], renovados.Roles);
            Assert.Equal(["A"], renovados.Valores(Tipo));
        }

        // ---- Guardados en la cuenta ----

        [Fact]
        public async Task Claim_guardado_esta_en_la_cookie_y_en_el_token_y_desaparece_del_renovado_tras_eliminarlo()
        {
            var (id, email) = await NuevaCuentaAsync();
            var claim = new Claim(Tipo, "X");
            await AnadirClaimGuardadoAsync(id, claim);

            using var cliente = await factory.IniciarSesionAsync(email);

            Assert.Contains(new ClaimDePrueba(Tipo, "X"), await ClaimsDeLaSesionAsync(cliente));

            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory);

            Assert.Equal(["X"], tokens.Valores(Tipo));

            await QuitarClaimGuardadoAsync(id, claim);
            TokensOidc renovados = await factory.RenovarTokensAsync(tokens.RefreshToken!);

            Assert.False(renovados.TieneClaim(Tipo));
        }

        [Fact]
        public async Task Claim_de_tipo_rol_guardado_no_da_el_rol_ni_en_la_cookie_ni_en_el_token_y_deja_un_aviso()
        {
            var (id, email) = await NuevaCuentaAsync();
            await AnadirClaimGuardadoAsync(id, new Claim(ClaimTypes.Role, nameof(Rol.Administrador)));
            await AnadirClaimGuardadoAsync(id, new Claim("role", nameof(Rol.Administrador)));

            using var cliente = await factory.IniciarSesionAsync(email);

            List<ClaimDePrueba> claims = await ClaimsDeLaSesionAsync(cliente);

            Assert.DoesNotContain(claims, c => c.Tipo is ClaimTypes.Role or "role");
            Assert.Equal(System.Net.HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/usuarios")).StatusCode);

            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory);

            Assert.Empty(tokens.Roles);

            using var conBearer = factory.CrearClienteBearer(tokens.AccessToken);

            Assert.Equal(System.Net.HttpStatusCode.Forbidden, (await conBearer.GetAsync("/api/usuarios")).StatusCode);
            Assert.Contains(factory.Logs.Avisos, a => a.Contains("reservado") && a.Contains(ClaimTypes.Role) && a.Contains("AspNetUserClaims"));
        }

        // ---- Tipos reservados calculados ----

        [Fact]
        public async Task Calculo_que_devuelve_el_tipo_del_identificador_se_descarta_y_deja_un_aviso()
        {
            var (id, email) = await NuevaCuentaAsync();
            factory.ProveedorClaims.Fijar(id, new Claim(ClaimTypes.NameIdentifier, "999999"), new Claim("sub", "999999"), new Claim("oi_scp", "api"));

            using var cliente = await factory.IniciarSesionAsync(email);

            List<ClaimDePrueba> claims = await ClaimsDeLaSesionAsync(cliente);

            Assert.Equal([id.ToString()], claims.Where(c => c.Tipo == ClaimTypes.NameIdentifier).Select(c => c.Valor));
            Assert.DoesNotContain(claims, c => c.Valor == "999999");

            // Sin pedir el scope api: un claim oi_scp del proveedor no debe añadirlo.
            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory, scope: "openid profile email roles offline_access");

            Assert.Equal([id.ToString()], tokens.Valores("sub"));
            Assert.DoesNotContain("api", tokens.Valores("scope").SelectMany(s => s.Split(' ')));
            Assert.Contains(factory.Logs.Avisos, a => a.Contains("reservado") && a.Contains(nameof(ProveedorClaimsDePrueba)));
        }

        // ---- Sin datos guardados ni cálculos ----

        [Fact]
        public async Task Sin_claims_guardados_ni_proveedores_el_token_solo_lleva_identidad_y_roles()
        {
            var (_, email) = await NuevaCuentaAsync(nameof(Rol.Administrador));

            using var cliente = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory);
            TokensOidc renovados = await factory.RenovarTokensAsync(tokens.RefreshToken!);

            string[] esperados = ["sub", "email", "name", "preferred_username", "role"];

            foreach (TokensOidc t in new[] { tokens, renovados })
            {
                Assert.DoesNotContain(t.NombresClaims, n => !n.StartsWith("oi_") && !EstandarDelToken.Contains(n) && !esperados.Contains(n));
                Assert.All(esperados, nombre => Assert.True(t.TieneClaim(nombre), $"Falta el claim '{nombre}'"));
            }
        }

        /// <summary>Claims que añade OpenIddict a todo access token (emisor, caducidad, scopes...).</summary>
        private static readonly string[] EstandarDelToken = ["iss", "iat", "exp", "nbf", "jti", "scope", "aud", "azp", "client_id", "token_usage"];
    }
}
