using IrregularVerbs.Application.Usuario.IRepositories;
using Microsoft.EntityFrameworkCore;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.Usuario
{
    public class RepositoryUsuario : IRepositoryUsuario
    {
        private readonly DbContext dbContext;

        public RepositoryUsuario(DbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void Dispose()
        {
            this.dbContext.Dispose();
        }

        public async Task<Domain.Usuario.Usuario?> Get(string userName, CancellationToken cancellationToken)
        {
            // Sin distinguir mayúsculas: lower() a ambos lados (la collation de la BD es determinista).
            return await this.dbContext.Usuarios.FirstOrDefaultAsync(u => u.UserName!.ToLower() == userName.ToLower(), cancellationToken);
        }

        public async Task<List<UsuarioParaAdministracion>> ListarParaAdministracion(CancellationToken cancellationToken)
        {
            var cuentas = await this.dbContext.Usuarios.AsNoTracking()
                .OrderBy(u => u.Email)
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.Nombre,
                    u.Apellidos,
                    u.PhoneNumber,
                    u.CreationDate,
                    u.EmailConfirmed,
                    u.LockoutEnd,
                    TienePassword = u.PasswordHash != null,
                    u.DebeCambiarPassword,
                })
                .ToListAsync(cancellationToken);

            var proveedores = (await this.dbContext.UserLogins.AsNoTracking()
                    .Select(l => new { l.UserId, Nombre = l.ProviderDisplayName ?? l.LoginProvider })
                    .ToListAsync(cancellationToken))
                .ToLookup(l => l.UserId, l => l.Nombre);

            var roles = (await (
                    from ur in this.dbContext.UserRoles.AsNoTracking()
                    join r in this.dbContext.Roles.AsNoTracking() on ur.RoleId equals r.Id
                    select new { ur.UserId, r.Name })
                    .ToListAsync(cancellationToken))
                .ToLookup(r => r.UserId, r => r.Name ?? string.Empty);

            return cuentas
                .Select(c => new UsuarioParaAdministracion(
                    c.Id, c.Email, c.Nombre, c.Apellidos, c.PhoneNumber, c.CreationDate, c.EmailConfirmed, c.LockoutEnd, c.TienePassword,
                    c.DebeCambiarPassword, proveedores[c.Id].OrderBy(p => p).ToList(), roles[c.Id].OrderBy(r => r).ToList()))
                .ToList();
        }
    }
}
