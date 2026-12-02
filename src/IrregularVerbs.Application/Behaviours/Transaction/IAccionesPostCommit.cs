namespace IrregularVerbs.Application.Behaviours.Transaction
{
    /// <summary>
    /// Cola de acciones (una por petición) que deben ejecutarse una vez confirmada la transacción.
    /// Sirve para sacar de la transacción todo lo que no sea acceso a datos (llamadas a Graph,
    /// Google Workspace, notificaciones, etc.), de forma que los bloqueos de la base de datos no se
    /// mantengan abiertos mientras se espera a un servicio externo.
    /// </summary>
    public interface IAccionesPostCommit
    {
        /// <summary>
        /// Encola una acción para ejecutarla después del commit de la transacción raíz.
        /// </summary>
        void Encolar(Func<CancellationToken, Task> accion);

        /// <summary>
        /// Ejecuta las acciones pendientes. Es reentrante: si ya se están ejecutando
        /// (una acción ha lanzado un nuevo request que vuelve a pasar por el pipeline),
        /// la llamada no hace nada.
        /// </summary>
        Task EjecutarPendientesAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Descarta las acciones pendientes (la transacción no se ha confirmado).
        /// </summary>
        void Descartar();
    }
}
