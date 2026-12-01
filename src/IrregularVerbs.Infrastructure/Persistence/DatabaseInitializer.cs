using IrregularVerbs.Infrastructure.Persistence.DBContext;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;

namespace IrregularVerbs.Infrastructure.Persistence
{
    public class DatabaseInitializer(DbContext dbContext, LogDbContext logDbContext)
    {
        private readonly DbContext _dbContext = dbContext;
        private readonly LogDbContext _logDbContext = logDbContext;

        public async Task InitializeDatabasesAsync(CancellationToken cancellationToken)
        {
            await _dbContext.Initialize(cancellationToken);

            // Después del principal: si ambos comparten base de datos, esta ya existe.
            await _logDbContext.Initialize(cancellationToken);
        }
    }
}
