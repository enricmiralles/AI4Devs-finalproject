using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Application.Clientes.EventHandlers;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.Domain.Tareas.Events;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using ClienteDominio = IrregularVerbs.Domain.Clientes.Cliente;

namespace Tests.IrregularVerbs.UnitTests.Application.Clientes.EventHandlers
{
    public class TareaCreadaEventHandlerTests
    {
        private readonly IRepositoryCliente repositorio = Substitute.For<IRepositoryCliente>();

        private Task Ejecutar(long idCliente)
        {
            var handler = new TareaCreadaEventHandler(this.repositorio);

            return handler.Handle(new DomainEventNotification<TareaCreadaEvent>(new TareaCreadaEvent(idCliente)), CancellationToken.None);
        }

        [Fact]
        public async Task Un_cliente_potencial_pasa_a_activo_y_se_guarda()
        {
            var cliente = new ClienteDominio("Acme", EstadoCliente.Potencial);
            this.repositorio.Obtener(3, Arg.Any<CancellationToken>()).Returns(cliente);

            await Ejecutar(3);

            Assert.Equal(EstadoCliente.Activo, cliente.Estado);
            await this.repositorio.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(EstadoCliente.Activo)]
        [InlineData(EstadoCliente.Obsoleto)]
        public async Task Un_cliente_que_no_es_potencial_no_cambia_ni_se_guarda(EstadoCliente estado)
        {
            var cliente = new ClienteDominio("Acme", estado);
            this.repositorio.Obtener(3, Arg.Any<CancellationToken>()).Returns(cliente);

            await Ejecutar(3);

            Assert.Equal(estado, cliente.Estado);
            await this.repositorio.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Un_cliente_inexistente_rechaza_la_operacion()
        {
            this.repositorio.Obtener(3, Arg.Any<CancellationToken>()).Returns((ClienteDominio?)null);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(3));

            Assert.Equal("ClienteNoEncontrado", ex.Codigo);
        }
    }
}
