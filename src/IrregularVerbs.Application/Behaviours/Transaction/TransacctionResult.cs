using Microsoft.EntityFrameworkCore.Storage;

namespace IrregularVerbs.Application.Behaviours.Transaction
{
    public class TransactionResult
    {
        public IDbContextTransaction CurrentTransaction { get; set; }
        public bool MustCommit { get; set; }

        /// <summary>
        /// Indica que esta es la petición que ha abierto el ámbito transaccional (no está anidada).
        /// Es true tanto si se ha creado transacción como si el nivel pedido era None y no había
        /// ninguna transacción en curso. Sólo la petición raíz ejecuta las acciones post-commit.
        /// </summary>
        public bool EsRaiz { get; set; }
    }
}
