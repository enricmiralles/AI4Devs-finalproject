using System.Collections.Concurrent;
using IrregularVerbs.Application.Rondas;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Domain.Rondas.Events;
using MediatR;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>
    /// Actividad simulada de las rondas, mientras no existen prácticas ni pruebas: la cuenta como proveedor y la borra al
    /// atender los eventos de la ronda. Sin actividad fijada, una ronda no tiene ninguna.
    /// </summary>
    public sealed class ActividadRondaDePrueba :
        IProveedorActividadRonda,
        INotificationHandler<DomainEventNotification<VerbosRondaCambiadosEvent>>,
        INotificationHandler<DomainEventNotification<RondaSinVerbosEvent>>,
        INotificationHandler<DomainEventNotification<RondaBorradaEvent>>
    {
        private readonly ConcurrentDictionary<int, ActividadRonda> actividad = new();

        public void Fijar(int idRonda, int practicas, int pruebas, int alumnos)
            => actividad[idRonda] = new ActividadRonda(practicas, pruebas, alumnos);

        public ActividadRonda De(int idRonda) => actividad.GetValueOrDefault(idRonda) ?? new ActividadRonda(0, 0, 0);

        public Task<ActividadRonda> ContarAsync(int idRonda, CancellationToken cancellationToken) => Task.FromResult(De(idRonda));

        public Task Handle(DomainEventNotification<VerbosRondaCambiadosEvent> aviso, CancellationToken cancellationToken)
        {
            int id = aviso.DomainEvent.RondaId;
            actividad[id] = new ActividadRonda(De(id).Practicas, 0, 0);

            return Task.CompletedTask;
        }

        public Task Handle(DomainEventNotification<RondaSinVerbosEvent> aviso, CancellationToken cancellationToken)
            => Borrar(aviso.DomainEvent.RondaId);

        public Task Handle(DomainEventNotification<RondaBorradaEvent> aviso, CancellationToken cancellationToken)
            => Borrar(aviso.DomainEvent.RondaId);

        private Task Borrar(int idRonda)
        {
            actividad.TryRemove(idRonda, out _);

            return Task.CompletedTask;
        }
    }
}
