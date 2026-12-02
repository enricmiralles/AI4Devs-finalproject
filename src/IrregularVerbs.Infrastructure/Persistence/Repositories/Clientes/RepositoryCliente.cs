using Microsoft.EntityFrameworkCore;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.Domain.Clientes;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.Clientes
{
    public class RepositoryCliente : IRepositoryCliente
    {
        private readonly DbContext dbContext;

        public RepositoryCliente(DbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<List<Cliente>> Listar(CancellationToken cancellationToken)
        {
            return this.dbContext.Clientes.AsNoTracking()
                .OrderBy(c => c.Nombre).ThenBy(c => c.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<Cliente?> Obtener(long id, CancellationToken cancellationToken)
        {
            return this.dbContext.Clientes.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task Add(Cliente cliente, CancellationToken cancellationToken)
        {
            this.dbContext.Clientes.Add(cliente);
            await this.dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task Delete(Cliente cliente, CancellationToken cancellationToken)
        {
            this.dbContext.Clientes.Remove(cliente);
            await this.dbContext.SaveChangesAsync(cancellationToken);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            return this.dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
