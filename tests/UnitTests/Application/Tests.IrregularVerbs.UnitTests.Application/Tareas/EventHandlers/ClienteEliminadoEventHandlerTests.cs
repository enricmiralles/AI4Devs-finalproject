using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Application.Tareas.EventHandlers;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.Domain.Clientes.Events;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Application.Tareas.EventHandlers
{
    public class ClienteEliminadoEventHandlerTests
    {
        private readonly IRepositoryTarea repositorio = Substitute.For<IRepositoryTarea>();

        private Task Ejecutar(long idCliente)
        {
            var handler = new ClienteEliminadoEventHandler(this.repositorio);

            return handler.Handle(new DomainEventNotification<ClienteEliminadoEvent>(new ClienteEliminadoEvent(idCliente)), CancellationToken.None);
        }

        [Fact]
        public async Task Un_cliente_con_tareas_no_se_puede_borrar()
        {
            this.repositorio.ExistenParaCliente(3, Arg.Any<CancellationToken>()).Returns(true);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(3));

            Assert.Equal("ClienteConTareas", ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public async Task Un_cliente_sin_tareas_se_puede_borrar()
        {
            this.repositorio.ExistenParaCliente(3, Arg.Any<CancellationToken>()).Returns(false);

            await Ejecutar(3);
        }
    }
}
