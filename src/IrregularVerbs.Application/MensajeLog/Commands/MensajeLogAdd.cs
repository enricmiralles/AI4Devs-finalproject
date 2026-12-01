using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.MensajeLog.IRepositories;
using IrregularVerbs.DTO.MensajeLog;
using MediatR;

namespace IrregularVerbs.Application.MensajeLog.Commands
{
    // Solo escribe en el contexto de logs: no necesita transacción sobre la BD principal.
    [SinReglasAcceso("Se lanza desde dentro de otras operaciones y desde procesos en segundo plano, sin persona asociada.")]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class MensajeLogAdd : IRequest<Unit>
    {
        public MensajeLogDTO Mensaje { get; private set; }

        public MensajeLogAdd(MensajeLogDTO mensaje)
        {
            Mensaje = mensaje;
        }
    }

    public class MensajeLogAddHandler : IRequestHandler<MensajeLogAdd, Unit>
    {
        private readonly IRepositoryMensajeLog repository;

        private readonly TimeProvider timeProvider;
        private readonly ICurrentUser currentUser;

        public MensajeLogAddHandler(IRepositoryMensajeLog repository, TimeProvider timeProvider, ICurrentUser current)
        {
            this.repository = repository;
            this.timeProvider = timeProvider;
            this.currentUser = current;
        }

        public async Task<Unit> Handle(MensajeLogAdd request, CancellationToken cancellationToken)
        {
            string user = this.currentUser.GetUserName();

            if(!String.IsNullOrEmpty(request.Mensaje.Usuario))
            {
                user = request.Mensaje.Usuario;
            }

            string mensaje = "";

            if (!String.IsNullOrEmpty(request.Mensaje.Identificador))
            {
                mensaje = $"{request.Mensaje.Identificador} - {request.Mensaje.Mensaje}";
            }
            else
            {
                mensaje = request.Mensaje.Mensaje;
            }

            Domain.MensajesLog.MensajeLog msg = new Domain.MensajesLog.MensajeLog(timeProvider.GetLocalNow().DateTime, request.Mensaje.Tipo, mensaje, user);

            await this.repository.Add(msg, cancellationToken);

            return Unit.Value;
        }
    }
}
