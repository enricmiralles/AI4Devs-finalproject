using IrregularVerbs.Application.Behaviours.LogPerformance;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Configuration;

using IrregularVerbs.Domain.Usuario;
using IrregularVerbs.DTO.Usuarios;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace IrregularVerbs.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddSingleton<Usuario.Auth.Registration.TokenCorreoSinConfirmar>();
            services.AddSingleton<Usuario.Auth.Registration.TokenCambioPassword>();
            services.AddSingleton<Usuario.Auth.Consentimiento.TokenConsentimientoOAuth>();
            services.AddSingleton<AdministracionUsuarios.GeneradorPassword>();

            // Identificador de la petición que registra LogPerformanceBehaviour (común por petición).
            services.AddScoped<ILogPerformanceRequestIdentifier, LogPerformanceRequestIdentifier>();

            // Cola de acciones diferidas al commit (común por petición).
            services.AddScoped<IAccionesPostCommit, AccionesPostCommit>();

            // Turno de los requests raíz sobre el DbContext scoped: dos requests concurrentes no comparten transacción.
            services.AddScoped<ICoordinadorTransacciones, CoordinadorTransacciones>();

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LogPerformanceBehaviour<,>));
            ////services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionPipeline<,>));


            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));

            return services;
        }
    }
}
