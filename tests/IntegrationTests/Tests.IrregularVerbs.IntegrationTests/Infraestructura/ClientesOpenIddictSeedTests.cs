using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenIddict.Abstractions;
using Tests.IrregularVerbs.IntegrationTests.Support;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Tests.IrregularVerbs.IntegrationTests.Infraestructura
{
    /// <summary>
    /// E2 RF-06: el seed (<c>OpenIddctWorker</c>) crea sus clientes de OpenIddict y, si ya existen, los actualiza con la
    /// configuración actual. Los clientes que no son del seed no se tocan.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ClientesOpenIddictSeedTests(IrregularVerbsWebFactory factory)
    {
        private Task EjecutarSeedAsync()
            => factory.Services.GetServices<IHostedService>().Single(s => s.GetType().Name == "OpenIddctWorker").StartAsync(CancellationToken.None);

        [Fact]
        public async Task El_seed_actualiza_un_cliente_existente_con_la_configuracion_actual()
        {
            string urlCliente = factory.UrlCliente();

            // Simula un cliente creado con otra configuración: otra URI de redirección y sin el permiso de refresh token.
            using (var scope = factory.Services.CreateScope())
            {
                var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
                object cliente = (await manager.FindByClientIdAsync("irregularverbs-wasm"))!;
                var descriptor = new OpenIddictApplicationDescriptor();
                await manager.PopulateAsync(descriptor, cliente);

                descriptor.RedirectUris.Clear();
                descriptor.RedirectUris.Add(new Uri("https://antigua.ejemplo.es/authentication/login-callback"));
                descriptor.Permissions.Remove(Permissions.GrantTypes.RefreshToken);
                await manager.UpdateAsync(cliente, descriptor);
            }

            await EjecutarSeedAsync();

            using (var scope = factory.Services.CreateScope())
            {
                var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
                object cliente = (await manager.FindByClientIdAsync("irregularverbs-wasm"))!;

                Assert.Equal([$"{urlCliente}/authentication/login-callback"], await manager.GetRedirectUrisAsync(cliente));
                Assert.Contains(Permissions.GrantTypes.RefreshToken, await manager.GetPermissionsAsync(cliente));
            }

            // El cliente actualizado sigue funcionando con su URI configurada.
            string email = TestApp.EmailUnico("seed");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            Assert.False(string.IsNullOrEmpty((await sesion.ObtenerTokensAsync(factory)).RefreshToken));
        }

        [Fact]
        public async Task El_seed_no_toca_los_clientes_que_no_son_suyos()
        {
            string clientId = $"ajeno-{Guid.NewGuid():N}";

            using (var scope = factory.Services.CreateScope())
            {
                var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
                await manager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = clientId,
                    ClientType = ClientTypes.Public,
                    DisplayName = "Cliente ajeno",
                    RedirectUris = { new Uri("https://ajeno.ejemplo.es/callback") },
                    Permissions = { Permissions.Endpoints.Authorization },
                });
            }

            await EjecutarSeedAsync();

            using (var scope = factory.Services.CreateScope())
            {
                var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
                object? cliente = await manager.FindByClientIdAsync(clientId);

                Assert.NotNull(cliente);
                Assert.Equal("Cliente ajeno", await manager.GetDisplayNameAsync(cliente));
                Assert.Equal(["https://ajeno.ejemplo.es/callback"], await manager.GetRedirectUrisAsync(cliente));
                Assert.Equal([Permissions.Endpoints.Authorization], await manager.GetPermissionsAsync(cliente));
            }
        }

        [Fact]
        public async Task El_cliente_de_Swagger_vuelve_a_la_direccion_publica_de_la_app()
        {
            // E2 RF-06 (hallazgo 8): Swagger lo sirve esta app, así que su URI de redirección usa Server:BaseURL.
            string urlPublica = factory.Services.GetRequiredService<IConfiguration>()["Server:BaseURL"]!;
            string redireccionSwagger = $"{urlPublica}/swagger/oauth2-redirect.html";

            using (var scope = factory.Services.CreateScope())
            {
                var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
                object cliente = (await manager.FindByClientIdAsync("irregularverbs"))!;

                Assert.Contains(redireccionSwagger, await manager.GetRedirectUrisAsync(cliente));
            }

            string email = TestApp.EmailUnico("swagger");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory, clientId: "irregularverbs", redirectUri: redireccionSwagger, scope: "openid api");

            Assert.Contains("api", tokens.Valores("scope").SelectMany(s => s.Split(' ')));
        }

        [Fact]
        public async Task Swagger_UI_usa_el_cliente_irregularverbs_con_PKCE()
        {
            using var cliente = factory.CrearCliente();

            // Los tests corren en el entorno Test, que no es Development: la app sirve la Swagger UI de fuera de desarrollo
            // (/swagger-info). Las dos configuran OAuth con ConfigurarOAuthSwagger (Program.cs).
            string html = await cliente.GetStringAsync("/swagger-info/index.html");
            string js = await cliente.GetStringAsync("/swagger-info/index.js");
            string configuracion = html + js;

            Assert.Contains("\"clientId\":\"irregularverbs\"", configuracion);
            Assert.Contains("\"usePkceWithAuthorizationCodeGrant\":true", configuracion);
        }

        [Fact]
        public async Task Swagger_solo_ofrece_el_inicio_de_sesion_interactivo()
        {
            using var cliente = factory.CrearCliente();

            using JsonDocument documento = JsonDocument.Parse(await cliente.GetStringAsync("/swagger/api/swagger.json"));
            JsonElement flujos = documento.RootElement.GetProperty("components").GetProperty("securitySchemes").GetProperty("OAuth2").GetProperty("flows");

            Assert.Equal(["authorizationCode"], flujos.EnumerateObject().Select(f => f.Name));
        }
    }
}
