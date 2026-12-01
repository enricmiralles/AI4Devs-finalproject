using IrregularVerbs.Application.Clientes.Commands;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using ClienteDominio = IrregularVerbs.Domain.Clientes.Cliente;

namespace Tests.IrregularVerbs.UnitTests.Application.Clientes.Commands
{
    public class ClienteCommandsTests
    {
        private readonly IRepositoryCliente repositorio = Substitute.For<IRepositoryCliente>();

        private static void AssertClave(string clave, ValidationException ex)
        {
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public async Task Crear_guarda_el_cliente_y_devuelve_sus_datos()
        {
            var handler = new CrearClienteCommandHandler(this.repositorio);

            var dto = await handler.Handle(
                new CrearClienteCommand(new GuardarClienteRequest { Nombre = " Acme ", Estado = EstadoCliente.Activo }),
                CancellationToken.None);

            Assert.Equal("Acme", dto.Nombre);
            Assert.Equal(EstadoCliente.Activo, dto.Estado);
            await this.repositorio.Received(1).Add(
                Arg.Is<ClienteDominio>(c => c.Nombre == "Acme" && c.Estado == EstadoCliente.Activo), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Crear_con_nombre_vacio_no_guarda_nada()
        {
            var handler = new CrearClienteCommandHandler(this.repositorio);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => handler.Handle(
                new CrearClienteCommand(new GuardarClienteRequest { Nombre = "", Estado = EstadoCliente.Activo }),
                CancellationToken.None));

            AssertClave("ClienteNombreObligatorio", ex);
            await this.repositorio.DidNotReceive().Add(Arg.Any<ClienteDominio>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Actualizar_cambia_el_cliente_y_guarda()
        {
            var cliente = new ClienteDominio("Acme", EstadoCliente.Potencial);
            this.repositorio.Obtener(7, Arg.Any<CancellationToken>()).Returns(cliente);
            var handler = new ActualizarClienteCommandHandler(this.repositorio);

            var dto = await handler.Handle(
                new ActualizarClienteCommand(7, new GuardarClienteRequest { Nombre = "Acme SL", Estado = EstadoCliente.Obsoleto }),
                CancellationToken.None);

            Assert.Equal("Acme SL", dto.Nombre);
            Assert.Equal(EstadoCliente.Obsoleto, dto.Estado);
            await this.repositorio.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Actualizar_un_cliente_inexistente_responde_cliente_no_encontrado()
        {
            this.repositorio.Obtener(7, Arg.Any<CancellationToken>()).Returns((ClienteDominio?)null);
            var handler = new ActualizarClienteCommandHandler(this.repositorio);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => handler.Handle(
                new ActualizarClienteCommand(7, new GuardarClienteRequest { Nombre = "Acme" }), CancellationToken.None));

            AssertClave("ClienteNoEncontrado", ex);
            await this.repositorio.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Eliminar_borra_el_cliente()
        {
            var cliente = new ClienteDominio("Acme", EstadoCliente.Activo);
            this.repositorio.Obtener(7, Arg.Any<CancellationToken>()).Returns(cliente);
            var handler = new EliminarClienteCommandHandler(this.repositorio);

            await handler.Handle(new EliminarClienteCommand(7), CancellationToken.None);

            await this.repositorio.Received(1).Delete(cliente, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Eliminar_un_cliente_inexistente_responde_cliente_no_encontrado()
        {
            this.repositorio.Obtener(7, Arg.Any<CancellationToken>()).Returns((ClienteDominio?)null);
            var handler = new EliminarClienteCommandHandler(this.repositorio);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => handler.Handle(new EliminarClienteCommand(7), CancellationToken.None));

            AssertClave("ClienteNoEncontrado", ex);
            await this.repositorio.DidNotReceive().Delete(Arg.Any<ClienteDominio>(), Arg.Any<CancellationToken>());
        }
    }
}
