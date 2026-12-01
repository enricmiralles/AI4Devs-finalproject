using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.MensajeLog.IRepositories;
using MediatR;
using IrregularVerbs.DTO.MensajeLog;

namespace IrregularVerbs.Application.MensajeLog.Commands
{
    // Solo escribe en el contexto de logs: no necesita transacción sobre la BD principal.
    [SinReglasAcceso("Se lanza desde dentro de otras operaciones y desde procesos en segundo plano, sin persona asociada.")]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class EstadisticaUsoAdd : IRequest<Unit>
    {
        public DatosNavegacionDTO Navegacion { get; private set; }

        public EstadisticaUsoAdd(DatosNavegacionDTO navegacion)
        {
            Navegacion = navegacion;
        }
    }

    public class EstadisticaUsoAddHandler : IRequestHandler<EstadisticaUsoAdd, Unit>
    {
        private readonly IRepositoryMensajeLog repository;

        private readonly TimeProvider timeProvider;
        private readonly ICurrentUser currentUser;

        public EstadisticaUsoAddHandler(IRepositoryMensajeLog repository, TimeProvider timeProvider, ICurrentUser current)
        {
            this.repository = repository;
            this.timeProvider = timeProvider;
            this.currentUser = current;
        }

        public async Task<Unit> Handle(EstadisticaUsoAdd request, CancellationToken cancellationToken)
        {
            string user = this.currentUser.GetUserName();

            if(!String.IsNullOrEmpty(request.Navegacion.Usuario))
            {
                user = request.Navegacion.Usuario;
            }


            Domain.MensajesLog.EstadisticaUso msg = new Domain.MensajesLog.EstadisticaUso(timeProvider.GetLocalNow().DateTime, request.Navegacion.Direccion, user);

            await this.repository.Add(msg, cancellationToken);

            return Unit.Value;
        }
    }
}
