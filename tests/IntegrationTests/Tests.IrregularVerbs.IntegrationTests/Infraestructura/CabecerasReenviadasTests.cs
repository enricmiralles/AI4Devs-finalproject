using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Infraestructura
{
    /// <summary>
    /// <c>Server:ForwardedHeaders</c>: detrás de un proxy o túnel que reenvía con otro <c>Host</c> (Dev Tunnels envía
    /// <c>localhost:7087</c>), OpenIddict tiene que anunciar sus endpoints con el host público de <c>X-Forwarded-Host</c>, y
    /// solo si es el de <c>Server:BaseURL</c> (aquí, el valor por defecto <c>localhost:7087</c>).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CabecerasReenviadasTests(IrregularVerbsWebFactory factory)
    {
        private static async Task<string> AuthorizationEndpointAsync(HttpClient cliente, string? hostReenviado)
        {
            var peticion = new HttpRequestMessage(HttpMethod.Get, "/.well-known/openid-configuration");
            if (hostReenviado is not null)
            {
                // Lo que envía un proxy real (Dev Tunnels): las tres cabeceras.
                peticion.Headers.Add("X-Forwarded-For", "203.0.113.10");
                peticion.Headers.Add("X-Forwarded-Host", hostReenviado);
                peticion.Headers.Add("X-Forwarded-Proto", "https");
            }

            var respuesta = await cliente.SendAsync(peticion);
            using var metadatos = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());

            return metadatos.RootElement.GetProperty("authorization_endpoint").GetString()!;
        }

        [Fact]
        public async Task Activado_los_endpoints_usan_el_host_reenviado_si_es_el_publico()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Server:ForwardedHeaders", "true"));
            using var cliente = app.CrearCliente();

            Assert.Equal("https://localhost:7087/connect/authorize", await AuthorizationEndpointAsync(cliente, "localhost:7087"));
            Assert.Equal("https://localhost/connect/authorize", await AuthorizationEndpointAsync(cliente, "atacante.example"));
        }

        [Fact]
        public async Task Desactivado_se_ignora_el_host_reenviado()
        {
            using var cliente = factory.CrearCliente();

            Assert.Equal("https://localhost/connect/authorize", await AuthorizationEndpointAsync(cliente, "localhost:7087"));
        }
    }
}
