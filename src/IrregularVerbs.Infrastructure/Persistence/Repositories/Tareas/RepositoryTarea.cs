using Microsoft.EntityFrameworkCore;
using Npgsql;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.Domain.Tareas;
using IrregularVerbs.Shared.Exceptions;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.Tareas
{
    public class RepositoryTarea : IRepositoryTarea
    {
        private readonly DbContext dbContext;

        public RepositoryTarea(DbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<List<Tarea>> Listar(CancellationToken cancellationToken)
        {
            return this.dbContext.Tareas.AsNoTracking()
                .OrderBy(t => t.Nombre).ThenBy(t => t.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<Tarea?> Obtener(long id, CancellationToken cancellationToken)
        {
            return this.dbContext.Tareas.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public Task<bool> ExistenParaCliente(long idCliente, CancellationToken cancellationToken)
        {
            return this.dbContext.Tareas.AnyAsync(t => t.IdCliente == idCliente, cancellationToken);
        }

        public async Task Add(Tarea tarea, CancellationToken cancellationToken)
        {
            this.dbContext.Tareas.Add(tarea);
            await this.GuardarAsync(cancellationToken);
        }

        public async Task Delete(Tarea tarea, CancellationToken cancellationToken)
        {
            this.dbContext.Tareas.Remove(tarea);
            await this.GuardarAsync(cancellationToken);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            return this.GuardarAsync(cancellationToken);
        }

        /// <summary>
        /// Guarda los cambios. La única FK de la tarea es la del cliente: si PostgreSQL la rechaza, el cliente no existe. La traducción
        /// se hace aquí porque es la capa que conoce el proveedor de base de datos. Sin excepción interna: la clave debe llegar al cliente.
        /// </summary>
        private async Task GuardarAsync(CancellationToken cancellationToken)
        {
            try
            {
                await this.dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
            {
                throw new ValidationException("ClienteNoEncontrado", string.Empty, null);
            }
        }
    }
}
