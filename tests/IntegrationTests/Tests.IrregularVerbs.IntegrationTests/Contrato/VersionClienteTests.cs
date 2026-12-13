using System.Net;
using IrregularVerbs.DTO.Errores;
using IrregularVerbs.DTO.Version;
using IrregularVerbsWeb.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Contrato
{
    /// <summary>Versión del cliente WebAssembly: rechazo de los clientes no admitidos y consulta de la versión vigente (specs/version-cliente).</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class VersionClienteTests(IrregularVerbsWebFactory factory)
    {
        private const string VersionNoAdmitida = "19990101";
        private const string VersionAnterior = "20250101";

        private static Task<HttpResponseMessage> GetAsync(HttpClient cliente, string ruta, string? version)
        {
            var peticion = new HttpRequestMessage(HttpMethod.Get, ruta);

            if (version is not null)
            {
                peticion.Headers.Add(VersionCliente.Cabecera, version);
            }

            return cliente.SendAsync(peticion);
        }

        private async Task<HttpClient> NuevaSesionAsync()
        {
            string email = TestApp.EmailUnico("version");
            await factory.CrearCuentaAsync(email);

            return await factory.IniciarSesionAsync(email);
        }

        [Fact]
        public async Task Version_admitida_ejecuta_la_operacion()
        {
            using var cliente = await NuevaSesionAsync();

            var respuesta = await GetAsync(cliente, "/api/mi-cuenta", VersionCliente.Actual);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task Version_no_admitida_responde_400_VersionClienteObsoleta_con_Recargar()
        {
            using var cliente = await NuevaSesionAsync();

            var respuesta = await GetAsync(cliente, "/api/mi-cuenta", VersionNoAdmitida);
            var error = await respuesta.LeerPeticionInvalidaAsync();

            Assert.Equal("VersionClienteObsoleta", error.CodigoError);
            Assert.Equal(RespuestaPeticionInvalidaAccion.Recargar, error.Accion);
        }

        [Fact]
        public async Task Version_no_admitida_no_ejecuta_la_operacion()
        {
            // Una operación que escribe: el rechazo llega antes que el binding y que el handler.
            using var cliente = await NuevaSesionAsync();
            var peticion = new HttpRequestMessage(HttpMethod.Post, "/api/usuarios/2147483647/desactivacion");
            peticion.Headers.Add(VersionCliente.Cabecera, VersionNoAdmitida);

            var respuesta = await cliente.SendAsync(peticion);
            var error = await respuesta.LeerPeticionInvalidaAsync();

            // Sin el rechazo por versión, la cuenta sin rol Administrador habría recibido 403 (sin cuerpo).
            Assert.Equal("VersionClienteObsoleta", error.CodigoError);
        }

        [Fact]
        public async Task Sin_cabecera_de_version_no_se_comprueba()
        {
            using var cliente = await NuevaSesionAsync();

            var respuesta = await GetAsync(cliente, "/api/mi-cuenta", version: null);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task Sin_sesion_la_version_no_admitida_no_cambia_el_401()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await GetAsync(cliente, "/api/mi-cuenta", VersionNoAdmitida);

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }

        [Fact]
        public async Task Consulta_de_version_desde_un_cliente_obsoleto_responde_200_e_indica_que_no_esta_admitido()
        {
            using var cliente = factory.CrearCliente();

            var datos = await (await GetAsync(cliente, "/api/version", VersionNoAdmitida)).LeerAsync<VersionClienteDTO>();

            Assert.Equal(VersionCliente.Actual, datos.VersionActual);
            Assert.False(datos.Admitida);
        }

        [Fact]
        public async Task Consulta_de_version_sin_sesion_ni_cabecera_devuelve_la_version_vigente()
        {
            using var cliente = factory.CrearCliente();

            var datos = await (await GetAsync(cliente, "/api/version", version: null)).LeerAsync<VersionClienteDTO>();

            Assert.Equal(VersionCliente.Actual, datos.VersionActual);
            Assert.False(datos.Admitida);
        }

        [Fact]
        public async Task Consulta_de_version_desde_un_cliente_admitido_indica_que_lo_esta()
        {
            using var cliente = factory.CrearCliente();

            var datos = await (await GetAsync(cliente, "/api/version", VersionCliente.Actual)).LeerAsync<VersionClienteDTO>();

            Assert.True(datos.Admitida);
        }

        [Fact]
        public async Task Una_version_anterior_añadida_a_la_lista_pasa_a_admitirse()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Version:1", VersionAnterior));
            using var cliente = app.CrearCliente();

            var respuesta = await GetAsync(cliente, "/api/version", VersionAnterior);
            var datos = await respuesta.LeerAsync<VersionClienteDTO>();

            Assert.True(datos.Admitida);
            Assert.Equal(VersionCliente.Actual, datos.VersionActual);
        }

        [Fact]
        public async Task Retirar_una_version_de_la_lista_con_la_app_en_marcha_rechaza_sus_llamadas_siguientes()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Version:1", VersionAnterior));
            using var cliente = app.CrearCliente();
            var configuracion = (IConfigurationRoot)app.Services.GetRequiredService<IConfiguration>();

            Assert.True((await (await GetAsync(cliente, "/api/version", VersionAnterior)).LeerAsync<VersionClienteDTO>()).Admitida);

            configuracion["Version:1"] = null;

            Assert.False((await (await GetAsync(cliente, "/api/version", VersionAnterior)).LeerAsync<VersionClienteDTO>()).Admitida);
        }

        [Fact]
        public void Arrancar_con_una_lista_sin_la_version_servida_impide_arrancar()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Version:0", VersionAnterior));

            var error = Assert.ThrowsAny<Exception>(() => app.CreateClient());

            Assert.Contains(VersionCliente.Actual, error.GetBaseException().Message);
            Assert.Contains("Version", error.GetBaseException().Message);
        }
    }
}
