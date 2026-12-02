using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.DTO.Tareas;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Tareas
{
    /// <summary>CRUD de tareas (<c>/api/tareas</c>) y su efecto sobre el cliente asignado.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class TareasApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("tareas.admin");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        private async Task<HttpClient> NuevaSesionAsync()
        {
            string email = TestApp.EmailUnico("tareas");
            await factory.CrearCuentaAsync(email);

            return await factory.IniciarSesionAsync(email);
        }

        private static async Task<ClienteDTO> NuevoClienteAsync(HttpClient admin, EstadoCliente estado)
            => await (await admin.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = "Cliente " + Guid.NewGuid().ToString("N"), Estado = estado })).LeerAsync<ClienteDTO>();

        private static Task<HttpResponseMessage> CrearTareaAsync(HttpClient sesion, long idCliente, string nombre = "Tarea", EstadoTarea estado = EstadoTarea.Pendiente)
            => sesion.PostAsJsonAsync("/api/tareas", new GuardarTareaRequest { Nombre = nombre, Estado = estado, IdCliente = idCliente });

        private static async Task<EstadoCliente> EstadoDeAsync(HttpClient sesion, long idCliente)
            => (await (await sesion.GetAsync($"/api/clientes/{idCliente}")).LeerAsync<ClienteDTO>()).Estado;

        [Fact]
        public async Task Sin_sesion_la_api_responde_401()
        {
            using var anonimo = factory.CrearCliente();

            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/api/tareas")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/api/tareas/1")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.PostAsJsonAsync("/api/tareas", new GuardarTareaRequest { Nombre = "x", IdCliente = 1 })).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.PutAsJsonAsync("/api/tareas/1", new GuardarTareaRequest { Nombre = "x", IdCliente = 1 })).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.DeleteAsync("/api/tareas/1")).StatusCode);
        }

        [Fact]
        public async Task El_alta_asigna_un_id_y_la_tarea_se_puede_consultar_y_listar()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, EstadoCliente.Activo);

            var creada = await (await CrearTareaAsync(sesion, cliente.Id, "  Llamar  ", EstadoTarea.EnCurso)).LeerAsync<TareaDTO>();

            Assert.True(creada.Id > 0);
            Assert.Equal("Llamar", creada.Nombre);
            Assert.Equal(EstadoTarea.EnCurso, creada.Estado);
            Assert.Equal(cliente.Id, creada.IdCliente);

            var leida = await (await sesion.GetAsync($"/api/tareas/{creada.Id}")).LeerAsync<TareaDTO>();
            Assert.Equal(cliente.Id, leida.IdCliente);

            var lista = await (await sesion.GetAsync("/api/tareas")).LeerAsync<List<TareaDTO>>();
            Assert.Single(lista, t => t.Id == creada.Id);
        }

        [Fact]
        public async Task Crear_una_tarea_pasa_el_cliente_potencial_a_activo_sin_que_haga_falta_ser_administrador()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, EstadoCliente.Potencial);

            // La tarea la crea un usuario sin rol: el cambio de estado del cliente lo hace el sistema, no esa persona.
            await (await CrearTareaAsync(sesion, cliente.Id)).LeerAsync<TareaDTO>();

            Assert.Equal(EstadoCliente.Activo, await EstadoDeAsync(sesion, cliente.Id));
        }

        [Theory]
        [InlineData(EstadoCliente.Activo)]
        [InlineData(EstadoCliente.Obsoleto)]
        public async Task Crear_una_tarea_no_cambia_a_un_cliente_que_no_es_potencial(EstadoCliente estado)
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, estado);

            await (await CrearTareaAsync(sesion, cliente.Id)).LeerAsync<TareaDTO>();

            Assert.Equal(estado, await EstadoDeAsync(sesion, cliente.Id));
        }

        [Fact]
        public async Task Una_tarea_rechazada_no_cambia_al_cliente_potencial()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, EstadoCliente.Potencial);

            var respuesta = await CrearTareaAsync(sesion, cliente.Id, "  ");

            Assert.Equal("TareaNombreObligatorio", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal(EstadoCliente.Potencial, await EstadoDeAsync(sesion, cliente.Id));
        }

        [Fact]
        public async Task El_alta_rechaza_un_cliente_sin_indicar_o_inexistente()
        {
            using var sesion = await NuevaSesionAsync();

            Assert.Equal("ClienteNoEncontrado", (await (await CrearTareaAsync(sesion, 0)).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("ClienteNoEncontrado", (await (await CrearTareaAsync(sesion, long.MaxValue)).LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task El_alta_rechaza_un_nombre_demasiado_largo_o_un_estado_desconocido()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, EstadoCliente.Activo);

            Assert.Equal("TareaNombreLongitud", (await (await CrearTareaAsync(sesion, cliente.Id, new string('a', 201))).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("TareaEstadoNoValido", (await (await CrearTareaAsync(sesion, cliente.Id, "x", (EstadoTarea)99)).LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Actualizar_cambia_nombre_estado_y_cliente_sin_tocar_el_estado_del_cliente()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var activo = await NuevoClienteAsync(admin, EstadoCliente.Activo);
            var potencial = await NuevoClienteAsync(admin, EstadoCliente.Potencial);
            var tarea = await (await CrearTareaAsync(sesion, activo.Id, "Antes")).LeerAsync<TareaDTO>();

            var actualizada = await (await sesion.PutAsJsonAsync($"/api/tareas/{tarea.Id}",
                new GuardarTareaRequest { Nombre = "Despues", Estado = EstadoTarea.Completado, IdCliente = potencial.Id })).LeerAsync<TareaDTO>();

            Assert.Equal("Despues", actualizada.Nombre);
            Assert.Equal(EstadoTarea.Completado, actualizada.Estado);
            Assert.Equal(potencial.Id, actualizada.IdCliente);
            // Solo el alta activa al cliente potencial.
            Assert.Equal(EstadoCliente.Potencial, await EstadoDeAsync(sesion, potencial.Id));
        }

        [Fact]
        public async Task Actualizar_rechaza_un_cliente_inexistente()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, EstadoCliente.Activo);
            var tarea = await (await CrearTareaAsync(sesion, cliente.Id)).LeerAsync<TareaDTO>();

            var respuesta = await sesion.PutAsJsonAsync($"/api/tareas/{tarea.Id}", new GuardarTareaRequest { Nombre = "x", IdCliente = long.MaxValue });

            Assert.Equal("ClienteNoEncontrado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Eliminar_borra_la_tarea_y_consultar_actualizar_o_eliminar_una_inexistente_responde_tarea_no_encontrada()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, EstadoCliente.Activo);
            var tarea = await (await CrearTareaAsync(sesion, cliente.Id)).LeerAsync<TareaDTO>();

            await (await sesion.DeleteAsync($"/api/tareas/{tarea.Id}")).LeerSinDatosAsync();

            Assert.Equal("TareaNoEncontrada", (await (await sesion.GetAsync($"/api/tareas/{tarea.Id}")).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("TareaNoEncontrada", (await (await sesion.PutAsJsonAsync($"/api/tareas/{tarea.Id}", new GuardarTareaRequest { Nombre = "x", IdCliente = cliente.Id })).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("TareaNoEncontrada", (await (await sesion.DeleteAsync($"/api/tareas/{tarea.Id}")).LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Un_cliente_con_tareas_no_se_puede_eliminar_hasta_borrar_sus_tareas()
        {
            using var sesion = await NuevaSesionAsync();
            using var admin = await NuevoAdministradorAsync();
            var cliente = await NuevoClienteAsync(admin, EstadoCliente.Activo);
            var tarea = await (await CrearTareaAsync(sesion, cliente.Id)).LeerAsync<TareaDTO>();

            Assert.Equal("ClienteConTareas", (await (await admin.DeleteAsync($"/api/clientes/{cliente.Id}")).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal(cliente.Id, (await (await sesion.GetAsync($"/api/clientes/{cliente.Id}")).LeerAsync<ClienteDTO>()).Id);

            await (await sesion.DeleteAsync($"/api/tareas/{tarea.Id}")).LeerSinDatosAsync();
            await (await admin.DeleteAsync($"/api/clientes/{cliente.Id}")).LeerSinDatosAsync();
        }
    }
}
