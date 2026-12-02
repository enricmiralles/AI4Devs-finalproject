using System.Collections.Concurrent;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.DTO.SignalR;
using IrregularVerbs.DTO.Tareas;
using IrregularVerbs.Infrastructure.SincronizacionCache;
using IrregularVerbs.Shared;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Clientes
{
    /// <summary>
    /// Avisos de cambio de clientes que invalidan la caché de los clientes conectados (ADR-T-0002). Se observan desde el canal en
    /// memoria de los circuitos de Server, que recibe los mismos avisos que el hub de SignalR, con dos suscriptores: el que hace
    /// la petición (cabecera <see cref="ContratoSincronizacionCache.CabeceraConexion"/>) y otro.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public sealed class SincronizacionCacheClientesTests : IDisposable
    {
        private readonly IrregularVerbsWebFactory factory;
        private readonly ConcurrentQueue<CambioEntidadDto> recibidosOrigen = new();
        private readonly ConcurrentQueue<CambioEntidadDto> recibidosOtro = new();
        private readonly string idOrigen = "origen-" + Guid.NewGuid().ToString("N");
        private readonly IDisposable suscripcionOrigen;
        private readonly IDisposable suscripcionOtro;

        public SincronizacionCacheClientesTests(IrregularVerbsWebFactory factory)
        {
            this.factory = factory;
            var canal = factory.Services.GetRequiredService<CanalCambiosEntidadesLocal>();
            this.suscripcionOrigen = canal.Suscribir(this.idOrigen, this.recibidosOrigen.Enqueue);
            this.suscripcionOtro = canal.Suscribir("otro-" + Guid.NewGuid().ToString("N"), this.recibidosOtro.Enqueue);
        }

        public void Dispose()
        {
            this.suscripcionOrigen.Dispose();
            this.suscripcionOtro.Dispose();
        }

        private async Task<HttpClient> AdministradorIdentificadoAsync()
        {
            string email = TestApp.EmailUnico("sincronizacion.admin");
            await this.factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            var sesion = await this.factory.IniciarSesionAsync(email);
            sesion.DefaultRequestHeaders.Add(ContratoSincronizacionCache.CabeceraConexion, this.idOrigen);
            return sesion;
        }

        private static async Task<ClienteDTO> CrearClienteAsync(HttpClient sesion, EstadoCliente estado = EstadoCliente.Activo)
            => await (await sesion.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = "Cliente " + Guid.NewGuid().ToString("N"), Estado = estado }))
                .LeerAsync<ClienteDTO>();

        private List<TipoCambioEntidad> AvisosDe(ConcurrentQueue<CambioEntidadDto> recibidos, long idCliente)
            => recibidos.Where(c => c.Entidad == EntidadSincronizada.Clientes && c.Id == idCliente).Select(c => c.Tipo).ToList();

        [Fact]
        public async Task Alta_modificacion_y_baja_avisan_a_las_demas_conexiones_y_no_a_la_que_hace_el_cambio()
        {
            using var sesion = await AdministradorIdentificadoAsync();

            var cliente = await CrearClienteAsync(sesion);
            await sesion.PutAsJsonAsync($"/api/clientes/{cliente.Id}", new GuardarClienteRequest { Nombre = cliente.Nombre + " SL", Estado = EstadoCliente.Obsoleto });
            await sesion.DeleteAsync($"/api/clientes/{cliente.Id}");

            // El aviso se envía después del commit y antes de la respuesta: ya ha llegado.
            Assert.Equal([TipoCambioEntidad.Alta, TipoCambioEntidad.Modificacion, TipoCambioEntidad.Baja], AvisosDe(this.recibidosOtro, cliente.Id));
            Assert.Empty(AvisosDe(this.recibidosOrigen, cliente.Id));
        }

        [Fact]
        public async Task Una_baja_rechazada_no_avisa()
        {
            using var sesion = await AdministradorIdentificadoAsync();
            var cliente = await CrearClienteAsync(sesion);
            (await sesion.PostAsJsonAsync("/api/tareas", new GuardarTareaRequest { Nombre = "Tarea", IdCliente = cliente.Id })).EnsureSuccessStatusCode();

            var respuesta = await sesion.DeleteAsync($"/api/clientes/{cliente.Id}");

            Assert.False(respuesta.IsSuccessStatusCode);
            Assert.DoesNotContain(TipoCambioEntidad.Baja, AvisosDe(this.recibidosOtro, cliente.Id));
        }

        [Fact]
        public async Task Una_tarea_que_activa_un_cliente_potencial_avisa_del_cambio_del_cliente()
        {
            using var sesion = await AdministradorIdentificadoAsync();
            var cliente = await CrearClienteAsync(sesion, EstadoCliente.Potencial);

            (await sesion.PostAsJsonAsync("/api/tareas", new GuardarTareaRequest { Nombre = "Tarea", IdCliente = cliente.Id })).EnsureSuccessStatusCode();

            Assert.Equal([TipoCambioEntidad.Alta, TipoCambioEntidad.Modificacion], AvisosDe(this.recibidosOtro, cliente.Id));
        }

        [Fact]
        public async Task Sin_cabecera_avisa_tambien_a_quien_hace_el_cambio()
        {
            string email = TestApp.EmailUnico("sincronizacion.admin");
            await this.factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            using var sesion = await this.factory.IniciarSesionAsync(email);

            var cliente = await CrearClienteAsync(sesion);

            Assert.Equal([TipoCambioEntidad.Alta], AvisosDe(this.recibidosOrigen, cliente.Id));
            Assert.Equal([TipoCambioEntidad.Alta], AvisosDe(this.recibidosOtro, cliente.Id));
        }
    }
}
