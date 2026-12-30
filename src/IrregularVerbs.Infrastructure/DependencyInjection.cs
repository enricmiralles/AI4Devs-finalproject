using IrregularVerbs.Application;

using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Configuration.Microsoft;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Infrastructure.Persistence;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;
using Microsoft.EntityFrameworkCore;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Infrastructure
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Cadena de conexión de <c>LogDbContext</c>: <c>ConnectionStrings:LogConnection</c> y, si no está definida o está
        /// vacía, <c>ConnectionStrings:DefaultConnection</c>. La usan el registro en DI y la factoría de diseño.
        /// </summary>
        public static string? CadenaConexionLogs(IConfiguration configuration)
        {
            var logConnection = configuration.GetConnectionString("LogConnection");
            return string.IsNullOrWhiteSpace(logConnection)
                ? configuration.GetConnectionString("DefaultConnection")
                : logConnection;
        }

        public static IServiceCollection AddInfraestructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddApplication();

            services.AddDbContext<DbContext>(options =>
            {
                ConfiguracionPostgreSql.UsarPostgreSql(options, configuration.GetConnectionString("DefaultConnection"));

                ////Añade Servicio OpenIddict vinculado al DbContext
                options.UseOpenIddict();
            }
            );

            // Contexto independiente de logs (MensajeLog, EstadisticaUso, LogPerformanceEntity).
            // LogConnection puede apuntar a la misma BD que DefaultConnection o a una distinta; si no
            // está definida (o está vacía) se usa DefaultConnection.
            services.AddDbContext<LogDbContext>(options =>
                LogDbContext.ConfigurePostgreSql(options, CadenaConexionLogs(configuration)));

            // var applicationInterfaces = Assembly.Load("IrregularVerbs.Application");
            // var infrastructureAssembly = Assembly.Load("IrregularVerbs.Infrastructure");

            // var applicationInterfacesRepository = applicationInterfaces.GetTypes()
            //    .Where(t => t.IsInterface && t.Namespace != null && t.Namespace.Contains(".IRepositories"));

            // var serviceImplementations = infrastructureAssembly.GetTypes()
            //    .Where(t => t.IsClass && t.Namespace != null && t.Namespace.Contains("IrregularVerbs.Infrastructure.Persistence.Repositories"));

            // foreach (var serviceInterface in applicationInterfacesRepository)
            // {
            //    var implementation = serviceImplementations.FirstOrDefault(c => serviceInterface.IsAssignableFrom(c) && !c.IsAbstract);
            //    if (implementation != null)
            //    {
            //        services.AddScoped(serviceInterface, implementation);
            //    }
            // }

            services.AddScoped<IrregularVerbs.Application.Interfaces.IGenericApplicationDbContext>(provider => provider.GetService<DbContext>());
            services.AddScoped<IrregularVerbs.Application.Interfaces.IRepositoryLogAccionesEF, Persistence.Repositories.LogAcciones.RepositoryLogAcciones>();
            services.AddScoped<IrregularVerbs.Application.MensajeLog.IRepositories.IRepositoryMensajeLog, IrregularVerbs.Infrastructure.Persistence.Repositories.MensajeLog.RepositoryMensajeLog>();
            services.AddScoped<IrregularVerbs.Application.Usuario.IRepositories.IRepositoryUsuario, IrregularVerbs.Infrastructure.Persistence.Repositories.Usuario.RepositoryUsuario>();
            services.AddScoped<IrregularVerbs.Application.Verbos.IRepositories.IRepositoryVerbo, Persistence.Repositories.Verbos.RepositoryVerbo>();
            services.AddScoped<IrregularVerbs.Application.Cursos.IRepositories.IRepositoryCurso, Persistence.Repositories.Cursos.RepositoryCurso>();

            services.AddScoped<IrregularVerbs.Application.Rondas.IRepositories.IRepositoryRonda, Persistence.Repositories.Rondas.RepositoryRonda>();
            services.AddSingleton<IFechaPlataforma, FechaPlataforma>();

            services.AddScoped<Application.Interfaces.ICurrentUser, CurrentUser>();

            services.AddScoped<IrregularVerbs.Application.Interfaces.IDomainEventService, DomainEvents.DomainEventService>();

            
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<SignalRSettings>>().Value);

            // Aviso a los clientes conectados de los cambios de las entidades que guardan en caché (ADR-T-0003). Se registra
            // siempre: sin SignalR solo avisa a los circuitos de Server (canal en memoria).
            services.AddSingleton<SincronizacionCache.CanalCambiosEntidadesLocal>();
            services.AddScoped<IrregularVerbs.Application.SincronizacionCache.INotificadorCambiosEntidades, SincronizacionCache.NotificadorCambiosEntidades>();
            

            

            // Interfaces Application
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<DbContext>());
            
            





            // Reloj inyectable (los tests de integración lo sustituyen por un reloj simulado).
            services.TryAddSingleton(TimeProvider.System);

            services.AddScoped<Persistence.DatabaseInitializer>();

            return services;
        }

        public static async Task InitializeDatabasesAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
        {
            // Create a new scope to retrieve scoped services
            using var scope = services.CreateScope();

            await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>()
                .InitializeDatabasesAsync(cancellationToken);
        }
    }
}
