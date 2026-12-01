using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Application.Behaviours.LogPerformance.Commands
{
    [LogPerformanceExcludeAttribute]
    [SinReglasAcceso("Lo envía FiltroErroresApi para registrar errores que no pasan por MediatR, sin persona asociada.")]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class LogPerformanceAdd : IRequest<Unit>
    {

        public LogPerformanceAdd(LogPerformanceEntity logEntity)
        {
                this.LogEntity = logEntity;
        }

        public LogPerformanceEntity LogEntity { get; private set; }
    }

    public class LogPerformanceAddHandler : IRequestHandler<LogPerformanceAdd, Unit>
    {
        private readonly ILogAccionesRepositoryEF _logAccionesRepository;
        public LogPerformanceAddHandler(ILogAccionesRepositoryEF logAccionesRepository)
        {
            _logAccionesRepository = logAccionesRepository;
        }
        public async Task<Unit> Handle(LogPerformanceAdd request, CancellationToken cancellationToken)
        {
            await _logAccionesRepository.LogAccionesAñadirAsync(request.LogEntity, cancellationToken);
            return Unit.Value;
        }
    }
}
