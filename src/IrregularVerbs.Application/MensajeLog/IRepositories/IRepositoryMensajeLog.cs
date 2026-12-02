namespace IrregularVerbs.Application.MensajeLog.IRepositories
{
    public interface IRepositoryMensajeLog : IDisposable
    {
        public Task<Domain.MensajesLog.MensajeLog> Add(Domain.MensajesLog.MensajeLog mensaje, CancellationToken cancellationToken);


        public Task<Domain.MensajesLog.EstadisticaUso> Add(Domain.MensajesLog.EstadisticaUso mensaje, CancellationToken cancellationToken);

        

        ////public Task Delete(Domain.Almacen.Pasillo pasillo, CancellationToken cancellationToken);
    }
}
