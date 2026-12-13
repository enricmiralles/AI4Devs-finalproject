using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IrregularVerbs.DTO.Errores;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;
using IrregularVerbs.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Contrato
{
    /// <summary>Contrato común de las respuestas de la API (specs/contrato-api).</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ContratoApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        private async Task<int> ContarRegistrosAsync(string requestId)
        {
            using var scope = factory.Services.CreateScope();
            var logs = scope.ServiceProvider.GetRequiredService<LogDbContext>();

            return await logs.LogAcciones.CountAsync(l => l.RequestID == requestId);
        }

        [Fact]
        public async Task ErrorInesperado_Responde500SinDetalleTecnicoYConElRequestIdDelLog()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/api/pruebas-contrato/error-inesperado");
            string texto = await respuesta.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
            Assert.DoesNotContain(ContratoDePrueba.DetalleTecnico, texto);

            var cuerpo = JsonSerializer.Deserialize<RespuestaApi>(texto, JsonSerializerOptions.Web)!;

            Assert.False(cuerpo.Success);
            Assert.IsType<RespuestaError>(cuerpo.Error);
            Assert.Equal("errorInesperado", JsonDocument.Parse(texto).RootElement.GetProperty("error").GetProperty("type").GetString());
            Assert.False(string.IsNullOrWhiteSpace(cuerpo.RequestId));
            Assert.True(await ContarRegistrosAsync(cuerpo.RequestId!) > 0, "El error inesperado debe quedar en el log con el requestId de la respuesta");
        }

        [Fact]
        public async Task ErrorControlado_Responde400ConElRequestIdDelLog()
        {
            using var admin = await NuevoAdministradorAsync();

            var respuesta = await admin.PostAsync("/api/usuarios/2147483647/desactivacion", null);
            string texto = await respuesta.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);

            var cuerpo = JsonSerializer.Deserialize<RespuestaApi>(texto, JsonSerializerOptions.Web)!;
            var error = Assert.IsType<RespuestaPeticionInvalida>(cuerpo.Error);

            Assert.False(cuerpo.Success);
            Assert.Equal("UsuarioNoEncontrado", error.CodigoError);
            Assert.Equal("peticionInvalida", JsonDocument.Parse(texto).RootElement.GetProperty("error").GetProperty("type").GetString());
            Assert.True(await ContarRegistrosAsync(cuerpo.RequestId!) > 0, "El error de negocio debe quedar en el log con el requestId de la respuesta");
        }

        [Fact]
        public async Task DosPeticiones_LlevanRequestIdDistinto()
        {
            using var cliente = factory.CrearCliente();

            var primera = await (await cliente.GetAsync("/api/pruebas-contrato/ok")).Content.ReadFromJsonAsync<RespuestaApi<string>>();
            var segunda = await (await cliente.GetAsync("/api/pruebas-contrato/ok")).Content.ReadFromJsonAsync<RespuestaApi<string>>();

            Assert.True(primera!.Success);
            Assert.Equal("ok", primera.Data);
            Assert.NotEqual(primera.RequestId, segunda!.RequestId);
        }

        [Fact]
        public async Task SinSesion_Responde401SinCuerpo()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/api/usuarios");

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
            Assert.Null(respuesta.Headers.Location);
            Assert.Equal(string.Empty, await respuesta.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task SinPermiso_Responde403SinCuerpo()
        {
            string email = TestApp.EmailUnico("sinrol");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await cliente.GetAsync("/api/usuarios");

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
            Assert.Equal(string.Empty, await respuesta.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task AccionExcluida_RespondeSinEnvoltorio()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/api/pruebas-contrato/excluida");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal("fichero de prueba", await respuesta.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task EndpointDeTokens_MantieneElFormatoOAuth2()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = "cliente-que-no-existe",
                ["client_secret"] = "x",
            }));

            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());

            // OAuth2 responde invalid_client con 401 y `error` como texto, sin el envoltorio de la API.
            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
            Assert.True(json.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.String);
            Assert.False(json.RootElement.TryGetProperty("success", out _));
            Assert.False(json.RootElement.TryGetProperty("requestId", out _));
        }
    }
}
