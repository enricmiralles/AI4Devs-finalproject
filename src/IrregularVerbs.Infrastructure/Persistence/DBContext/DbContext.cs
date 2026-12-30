using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace IrregularVerbs.Infrastructure.Persistence.DBContext
{
    public class DbContext : IdentityDbContext<Domain.Usuario.Usuario, IdentityRole<int>, int>, IGenericApplicationDbContext, IUnitOfWork
    {
        protected readonly IDomainEventService domainEventService;
        protected readonly ILogger<DbContext> logger;

        public DbContext(IDomainEventService domainEventService, ILogger<DbContext> logger, DbContextOptions<DbContext> options) : base(options)
        {
            this.domainEventService = domainEventService;
            this.logger = logger;
        }

        ////Tabla usuario, no se añade por ser entidad de autenticaicón (usuaarios de IdentityDbContext),
        ////Al heredar de IdentityDbContext, ya se añade la tabla de usuarios.

        

        public DbSet<Domain.Usuario.Usuario> Usuarios { get; set; }

        public DbSet<Domain.Verbos.Verbo> Verbos { get; set; }

        public DbSet<Domain.Cursos.Curso> Cursos { get; set; }

        public DbSet<Domain.Rondas.Ronda> Rondas { get; set; }

        //// MensajeLog, EstadisticaUso y LogPerformanceEntity viven en LogDbContext (Persistence/LogDBContext).

        protected override void OnModelCreating(ModelBuilder builder)
        {
            ////Lamamos a la base para que se creen los modelos relacionados con Identity

            base.OnModelCreating(builder);

            // Extensión pgvector. Las columnas de texto usan la collation de la base de datos (determinista): las búsquedas
            // por texto sin distinguir mayúsculas usan lower() o ILIKE (ver ConfiguracionPostgreSql).
            ConfiguracionPostgreSql.DeclararExtensionVector(builder);

            // Solo las configuraciones de este namespace; las de Persistence.LogDBContext pertenecen a LogDbContext.
            var configurationsNamespace = typeof(DbContext).Namespace + ".EntitiesConfiguration";
            builder.ApplyConfigurationsFromAssembly(
                typeof(DbContext).Assembly,
                t => t.Namespace == configurationsNamespace);

            // Configurar OpenIddict (crea las tablas necesarias)
            builder.UseOpenIddict();
        }

        // Orden de publicación de los eventos de dominio al guardar:
        //  1. Los de las entidades borradas, ANTES de base.SaveChanges: la entidad borrada todavía existe en la BD y sus
        //     handlers pueden rechazar el borrado (excepción: no llega a ejecutarse ningún DELETE) o limpiar referencias
        //     que impedirían el DELETE (FK Restrict). Esos handlers MUST NOT llamar a SaveChanges: sus cambios los guarda
        //     la llamada en curso, en el mismo lote que el borrado.
        //  2. Los del resto de entidades, DESPUÉS de base.SaveChanges.
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            List<DomainEvent> eventosDeBorrado = await this.GetEventsForDeletedEntries();
            await this.PublishDeletedEntriesEvents(eventosDeBorrado);

            var result = await base.SaveChangesAsync(cancellationToken);

            await this.DispatchEvents();

            return result;
        }

        public override int SaveChanges()
        {
            List<DomainEvent> eventosDeBorrado = this.GetEventsForDeletedEntries().GetAwaiter().GetResult();
            this.PublishDeletedEntriesEvents(eventosDeBorrado).GetAwaiter().GetResult();

            int result = base.SaveChanges();

            this.DispatchEvents().GetAwaiter().GetResult();

            return result;

        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {

            List<DomainEvent> eventosDeBorrado = this.GetEventsForDeletedEntries().GetAwaiter().GetResult();
            this.PublishDeletedEntriesEvents(eventosDeBorrado).GetAwaiter().GetResult();

            int result = base.SaveChanges(acceptAllChangesOnSuccess);

            this.DispatchEvents().GetAwaiter().GetResult();

            return result;
        }


        public async Task<TransactionResult> BeginTransactionAsync(IrregularVerbs.Application.Behaviours.Transaction.TransactionLevel level, CancellationToken cancellationToken)
        {
            try
            {
                var res = new TransactionResult();
                if (this.Database.CurrentTransaction == null)
                {
                    // Nadie ha abierto transacción antes: esta petición es la raíz del ámbito transaccional.
                    res.EsRaiz = true;

                    System.Data.IsolationLevel? dbTranslevel = System.Data.IsolationLevel.Unspecified;
                    switch (level)
                    {
                        case TransactionLevel.None:
                            dbTranslevel = null;
                            break;
                        case TransactionLevel.Default:
                            dbTranslevel = System.Data.IsolationLevel.Unspecified;
                            break;

                        case TransactionLevel.ReadCommitted:
                            dbTranslevel = System.Data.IsolationLevel.ReadCommitted;
                            break;
                        case TransactionLevel.ReadUncommitted:
                            dbTranslevel = System.Data.IsolationLevel.ReadUncommitted;
                            break;

                        case TransactionLevel.RepeatableRead:
                            dbTranslevel = System.Data.IsolationLevel.RepeatableRead;
                            break;

                        case TransactionLevel.Serializable:
                            dbTranslevel = System.Data.IsolationLevel.Serializable;
                            break;

                        case TransactionLevel.Snapshot:
                            dbTranslevel = System.Data.IsolationLevel.Snapshot;
                            break;
                    }

                    if (dbTranslevel.HasValue)
                    {
                        res.CurrentTransaction = await this.Database.BeginTransactionAsync(dbTranslevel.Value, cancellationToken);
                        res.MustCommit = true;
                    }
                    else
                    {
                        res.CurrentTransaction = null;
                        res.MustCommit = false;
                    }
                }
                else
                {
                    res.CurrentTransaction = this.Database.CurrentTransaction;
                    res.MustCommit = false;
                }

                return res;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Initialize(CancellationToken cancellationToken)
        {
            try
            {
                var migracionesPendientes = (await this.GetPendingMigrationsAsyncStatic(cancellationToken)) ??
                    [];
                if (migracionesPendientes.Any())
                {
                    await this.MigrateAsyncStatic(cancellationToken);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        internal async Task<List<DomainEvent>> GetEventsForDeletedEntries()
        {
            List<DomainEvent> listadoEventos = new List<DomainEvent>();
            var domainEventEntity = this.ChangeTracker.Entries<IHasDomainEvents>().Where(e => e.State == EntityState.Deleted).Select(e => e.Entity).Where(e => e.Events.Any()).ToArray();

            foreach (var entity in domainEventEntity)
            {
                listadoEventos.AddRange(entity.Events.ToArray());
                entity.ClearEvents();
            }

            return listadoEventos;
        }

        /// <summary>Publica los eventos recogidos de las entidades borradas (antes de guardar).</summary>
        internal async Task PublishDeletedEntriesEvents(List<DomainEvent> eventosDeBorrado)
        {
            foreach (DomainEvent evento in eventosDeBorrado)
            {
                await this.domainEventService.Publish(evento);
            }
        }

        /// <summary>Publica los eventos de las entidades que siguen en el contexto (después de guardar).</summary>
        internal async Task DispatchEvents()
        {
            var domainEventEntity = this.ChangeTracker.Entries<IHasDomainEvents>().Select(e => e.Entity).Where(e => e.Events.Any()).ToArray();

            foreach (var entity in domainEventEntity)
            {
                var events = entity.Events.ToArray();
                entity.ClearEvents();
                foreach (var domainEvent in events)
                {
                    await this.domainEventService.Publish(domainEvent);
                }
            }
        }

        private async Task<IEnumerable<string>> GetPendingMigrationsAsyncStatic(CancellationToken cancellationToken)
        {
            try
            {
                return await this.Database.GetPendingMigrationsAsync(cancellationToken) ??
                    new List<string>().AsEnumerable();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async Task MigrateAsyncStatic(CancellationToken cancellationToken)
        {
            try
            {
                await this.Database.MigrateAsync(cancellationToken);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
