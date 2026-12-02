
using IrregularVerbs.Application.Behaviours.Transaction;


namespace IrregularVerbs.Application.Interfaces
{
    /// <summary>
    /// Esta interface representa la conexión a datos de la aplicación.
    /// En la capa de infraestructura se registrá este servicio genérico (IApplicationDbContext) vinculado al dbcontext del módulo, 
    /// con el fin que aplique transacciones, y eventos del dominio
    /// </summary>
    public interface IGenericApplicationDbContext
    {

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<TransactionResult> BeginTransactionAsync(IrregularVerbs.Application.Behaviours.Transaction.TransactionLevel level,  CancellationToken cancellationToken);

        Task Initialize(CancellationToken cancellationToken);

    }


}
