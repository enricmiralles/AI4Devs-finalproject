using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;
using EstadisticaUsoDominio = IrregularVerbs.Domain.MensajesLog.EstadisticaUso;
using MensajeLogDominio = IrregularVerbs.Domain.MensajesLog.MensajeLog;

namespace Tests.IrregularVerbs.IntegrationTests.RegistroCliente
{
    /// <summary>
    /// Registro de los errores y las navegaciones del cliente (<c>/api/logs-cliente</c>): anónimo, con el usuario de la sesión si
    /// la hay y con límite de peticiones.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ClientLogsApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<List<MensajeLogDominio>> ErroresConAsync(string marca)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LogDbContext>();

            return await db.MensajesLog.AsNoTracking().Where(m => m.Mensaje.Contains(marca)).ToListAsync();
        }

        private async Task<List<EstadisticaUsoDominio>> NavegacionesAAsync(string ruta)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LogDbContext>();

            return await db.EstadisticaUso.AsNoTracking().Where(e => e.Path == ruta).ToListAsync();
        }

        [Fact]
        public async Task Sin_sesion_el_error_se_registra_sin_usuario()
        {
            using var anonimo = factory.CrearCliente();
            string marca = Guid.NewGuid().ToString("N");

            var respuesta = await anonimo.PostAsJsonAsync("/api/logs-cliente/errores", new ErrorClienteDTO
            {
                Mensaje = $"Fallo {marca}",
                Detalle = "System.InvalidOperationException: traza",
                Direccion = "clientes?filtro=privado",
            });

            await respuesta.LeerSinDatosAsync();
            var log = Assert.Single(await ErroresConAsync(marca));
            Assert.Equal(TipoAviso.Error, log.Tipo);
            Assert.Null(log.Usuario);
            Assert.StartsWith($"[Cliente] /clientes - Fallo {marca}", log.Mensaje);
            Assert.Contains("System.InvalidOperationException: traza", log.Mensaje);
            Assert.DoesNotContain("privado", log.Mensaje);
        }

        [Fact]
        public async Task Con_sesion_el_error_se_registra_con_el_usuario_de_la_sesion()
        {
            string email = TestApp.EmailUnico("logs.cliente");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            string marca = Guid.NewGuid().ToString("N");

            (await sesion.PostAsJsonAsync("/api/logs-cliente/errores", new ErrorClienteDTO { Mensaje = marca })).EnsureSuccessStatusCode();

            Assert.Equal(email, Assert.Single(await ErroresConAsync(marca)).Usuario, ignoreCase: true);
        }

        [Fact]
        public async Task Un_error_sin_mensaje_responde_LogClienteMensajeObligatorio()
        {
            using var anonimo = factory.CrearCliente();

            var error = await (await anonimo.PostAsJsonAsync("/api/logs-cliente/errores", new ErrorClienteDTO { Mensaje = " " })).LeerPeticionInvalidaAsync();

            Assert.Equal("LogClienteMensajeObligatorio", error.CodigoError);
        }

        [Fact]
        public async Task La_navegacion_se_guarda_como_estadistica_sin_consulta_y_con_el_usuario_de_la_sesion_si_la_hay()
        {
            string ruta = $"/prueba-{Guid.NewGuid():N}";
            using var anonimo = factory.CrearCliente();
            string email = TestApp.EmailUnico("logs.navegacion");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);

            await (await anonimo.PostAsJsonAsync("/api/logs-cliente/navegaciones", new NavegacionClienteDTO { Direccion = ruta + "?q=1" })).LeerSinDatosAsync();
            await (await sesion.PostAsJsonAsync("/api/logs-cliente/navegaciones", new NavegacionClienteDTO { Direccion = ruta })).LeerSinDatosAsync();

            var navegaciones = await NavegacionesAAsync(ruta);
            Assert.Equal(2, navegaciones.Count);
            Assert.Contains(navegaciones, n => n.Usuario is null);
            Assert.Contains(navegaciones, n => string.Equals(n.Usuario, email, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task Una_navegacion_sin_ruta_responde_LogClienteDireccionObligatoria()
        {
            using var anonimo = factory.CrearCliente();

            var error = await (await anonimo.PostAsJsonAsync("/api/logs-cliente/navegaciones", new NavegacionClienteDTO { Direccion = "" })).LeerPeticionInvalidaAsync();

            Assert.Equal("LogClienteDireccionObligatoria", error.CodigoError);
        }

        [Fact]
        public async Task Pasado_el_limite_de_peticiones_por_minuto_responde_429()
        {
            // Otra instancia de la app, con su propio contador: no consume el límite de los demás tests.
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("LogsCliente:PeticionesPorMinuto", "2"));
            using var anonimo = app.CrearCliente();
            var navegacion = new NavegacionClienteDTO { Direccion = $"/prueba-limite-{Guid.NewGuid():N}" };

            Assert.Equal(HttpStatusCode.OK, (await anonimo.PostAsJsonAsync("/api/logs-cliente/navegaciones", navegacion)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await anonimo.PostAsJsonAsync("/api/logs-cliente/navegaciones", navegacion)).StatusCode);

            var rechazada = await anonimo.PostAsJsonAsync("/api/logs-cliente/navegaciones", navegacion);

            Assert.Equal(HttpStatusCode.TooManyRequests, rechazada.StatusCode);
            Assert.Equal(string.Empty, await rechazada.Content.ReadAsStringAsync());
        }
    }
}
