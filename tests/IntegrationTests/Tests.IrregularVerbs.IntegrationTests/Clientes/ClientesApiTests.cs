using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Clientes
{
    /// <summary>CRUD de clientes (<c>/api/clientes</c>): la consulta es de cualquier usuario con sesión; alta, edición y baja, del Administrador.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ClientesApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("clientes.admin");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        private async Task<HttpClient> NuevaSesionSinRolAsync()
        {
            string email = TestApp.EmailUnico("clientes.sinrol");
            await factory.CrearCuentaAsync(email);

            return await factory.IniciarSesionAsync(email);
        }

        private static async Task<ClienteDTO> CrearAsync(HttpClient cliente, string nombre, EstadoCliente estado = EstadoCliente.Potencial)
            => await (await cliente.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = nombre, Estado = estado })).LeerAsync<ClienteDTO>();

        [Fact]
        public async Task Sin_sesion_la_api_responde_401()
        {
            using var anonimo = factory.CrearCliente();

            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/api/clientes")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/api/clientes/1")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = "x" })).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.PutAsJsonAsync("/api/clientes/1", new GuardarClienteRequest { Nombre = "x" })).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.DeleteAsync("/api/clientes/1")).StatusCode);
        }

        [Fact]
        public async Task Sin_rol_de_administrador_se_puede_consultar_pero_no_dar_de_alta_editar_ni_eliminar()
        {
            using var admin = await NuevoAdministradorAsync();
            var cliente = await CrearAsync(admin, "Cliente " + Guid.NewGuid().ToString("N"));
            using var sinRol = await NuevaSesionSinRolAsync();

            Assert.Equal(cliente.Id, (await (await sinRol.GetAsync($"/api/clientes/{cliente.Id}")).LeerAsync<ClienteDTO>()).Id);
            Assert.Contains(await (await sinRol.GetAsync("/api/clientes")).LeerAsync<List<ClienteDTO>>(), c => c.Id == cliente.Id);

            Assert.Equal(HttpStatusCode.Forbidden, (await sinRol.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = "x" })).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await sinRol.PutAsJsonAsync($"/api/clientes/{cliente.Id}", new GuardarClienteRequest { Nombre = "x" })).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await sinRol.DeleteAsync($"/api/clientes/{cliente.Id}")).StatusCode);

            // Nada de lo anterior ha cambiado el cliente.
            Assert.Equal(cliente.Nombre, (await (await admin.GetAsync($"/api/clientes/{cliente.Id}")).LeerAsync<ClienteDTO>()).Nombre);
        }

        [Fact]
        public async Task El_alta_asigna_un_id_y_el_cliente_se_puede_consultar_y_listar()
        {
            using var sesion = await NuevoAdministradorAsync();
            string nombre = "Cliente " + Guid.NewGuid().ToString("N");

            var creado = await CrearAsync(sesion, $"  {nombre}  ", EstadoCliente.Activo);

            Assert.True(creado.Id > 0);
            Assert.Equal(nombre, creado.Nombre);
            Assert.Equal(EstadoCliente.Activo, creado.Estado);

            var leido = await (await sesion.GetAsync($"/api/clientes/{creado.Id}")).LeerAsync<ClienteDTO>();
            Assert.Equal(nombre, leido.Nombre);
            Assert.Equal(EstadoCliente.Activo, leido.Estado);

            var lista = await (await sesion.GetAsync("/api/clientes")).LeerAsync<List<ClienteDTO>>();
            Assert.Single(lista, c => c.Id == creado.Id);
        }

        [Fact]
        public async Task El_listado_sale_ordenado_por_nombre()
        {
            using var sesion = await NuevoAdministradorAsync();
            string prefijo = Guid.NewGuid().ToString("N");
            await CrearAsync(sesion, prefijo + "-b");
            await CrearAsync(sesion, prefijo + "-a");

            var lista = await (await sesion.GetAsync("/api/clientes")).LeerAsync<List<ClienteDTO>>();

            var propios = lista.Where(c => c.Nombre.StartsWith(prefijo)).Select(c => c.Nombre).ToList();
            Assert.Equal(new[] { prefijo + "-a", prefijo + "-b" }, propios);
        }

        [Fact]
        public async Task El_alta_rechaza_un_nombre_vacio_o_demasiado_largo()
        {
            using var sesion = await NuevoAdministradorAsync();

            var vacio = await sesion.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = "  " });
            Assert.Equal("ClienteNombreObligatorio", (await vacio.LeerPeticionInvalidaAsync()).CodigoError);

            var largo = await sesion.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = new string('a', 201) });
            Assert.Equal("ClienteNombreLongitud", (await largo.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task El_alta_rechaza_un_estado_desconocido()
        {
            using var sesion = await NuevoAdministradorAsync();

            var respuesta = await sesion.PostAsJsonAsync("/api/clientes", new GuardarClienteRequest { Nombre = "Acme", Estado = (EstadoCliente)99 });

            Assert.Equal("ClienteEstadoNoValido", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Actualizar_cambia_el_nombre_y_el_estado()
        {
            using var sesion = await NuevoAdministradorAsync();
            var creado = await CrearAsync(sesion, "Antes " + Guid.NewGuid().ToString("N"));

            var actualizado = await (await sesion.PutAsJsonAsync($"/api/clientes/{creado.Id}",
                new GuardarClienteRequest { Nombre = "Despues", Estado = EstadoCliente.Obsoleto })).LeerAsync<ClienteDTO>();

            Assert.Equal(creado.Id, actualizado.Id);
            Assert.Equal("Despues", actualizado.Nombre);
            Assert.Equal(EstadoCliente.Obsoleto, actualizado.Estado);

            var leido = await (await sesion.GetAsync($"/api/clientes/{creado.Id}")).LeerAsync<ClienteDTO>();
            Assert.Equal("Despues", leido.Nombre);
            Assert.Equal(EstadoCliente.Obsoleto, leido.Estado);
        }

        [Fact]
        public async Task Eliminar_borra_el_cliente()
        {
            using var sesion = await NuevoAdministradorAsync();
            var creado = await CrearAsync(sesion, "Borrar " + Guid.NewGuid().ToString("N"));

            await (await sesion.DeleteAsync($"/api/clientes/{creado.Id}")).LeerSinDatosAsync();

            var lista = await (await sesion.GetAsync("/api/clientes")).LeerAsync<List<ClienteDTO>>();
            Assert.DoesNotContain(lista, c => c.Id == creado.Id);
            Assert.Equal("ClienteNoEncontrado", (await (await sesion.GetAsync($"/api/clientes/{creado.Id}")).LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Consultar_actualizar_o_eliminar_un_cliente_inexistente_responde_cliente_no_encontrado()
        {
            using var sesion = await NuevoAdministradorAsync();
            const long idInexistente = long.MaxValue;

            Assert.Equal("ClienteNoEncontrado", (await (await sesion.GetAsync($"/api/clientes/{idInexistente}")).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("ClienteNoEncontrado", (await (await sesion.PutAsJsonAsync($"/api/clientes/{idInexistente}", new GuardarClienteRequest { Nombre = "x" })).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("ClienteNoEncontrado", (await (await sesion.DeleteAsync($"/api/clientes/{idInexistente}")).LeerPeticionInvalidaAsync()).CodigoError);
        }
    }
}
