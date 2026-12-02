using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Clientes.EventHandlers;
using IrregularVerbs.Application.SincronizacionCache;
using IrregularVerbs.Domain.Clientes.Events;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.DTO.SignalR;
using IrregularVerbs.Shared;
using Microsoft.Extensions.Logging.Abstractions;
using ClienteDominio = IrregularVerbs.Domain.Clientes.Cliente;

namespace Tests.IrregularVerbs.UnitTests.Application.Clientes.EventHandlers
{
    public class ClienteCambiadoEventHandlerTests
    {
        private readonly AccionesPostCommit accionesPostCommit = new(NullLogger<AccionesPostCommit>.Instance);
        private readonly INotificadorCambiosEntidades notificador = Substitute.For<INotificadorCambiosEntidades>();

        private Task Tratar(ClienteCambiadoEvent evento)
        {
            var handler = new ClienteCambiadoEventHandler(this.accionesPostCommit, this.notificador);

            return handler.Handle(new DomainEventNotification<ClienteCambiadoEvent>(evento), CancellationToken.None);
        }

        private static ClienteDominio ClienteConId(long id)
        {
            var cliente = new ClienteDominio("Acme", EstadoCliente.Activo);
            typeof(ClienteDominio).GetProperty(nameof(ClienteDominio.Id))!.SetValue(cliente, id);
            return cliente;
        }

        [Theory]
        [InlineData(TipoCambioEntidad.Alta)]
        [InlineData(TipoCambioEntidad.Modificacion)]
        [InlineData(TipoCambioEntidad.Baja)]
        public async Task Avisa_del_cambio_del_cliente_despues_del_commit(TipoCambioEntidad tipo)
        {
            await Tratar(new ClienteCambiadoEvent(ClienteConId(7), tipo));

            // Dentro de la transacción no se avisa: solo se encola.
            await this.notificador.DidNotReceiveWithAnyArgs().NotificarAsync(default!, default);

            await this.accionesPostCommit.EjecutarPendientesAsync(CancellationToken.None);

            await this.notificador.Received(1).NotificarAsync(
                Arg.Is<CambioEntidadDto>(c => c.Entidad == EntidadSincronizada.Clientes && c.Id == 7 && c.Tipo == tipo),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Si_la_transaccion_no_se_confirma_no_se_avisa()
        {
            await Tratar(new ClienteCambiadoEvent(ClienteConId(7), TipoCambioEntidad.Baja));

            this.accionesPostCommit.Descartar();
            await this.accionesPostCommit.EjecutarPendientesAsync(CancellationToken.None);

            await this.notificador.DidNotReceiveWithAnyArgs().NotificarAsync(default!, default);
        }
    }
}
