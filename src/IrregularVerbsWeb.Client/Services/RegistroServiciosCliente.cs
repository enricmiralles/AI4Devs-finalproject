using IrregularVerbsWeb.Client.Services.Sincronizacion;
using Microsoft.Extensions.DependencyInjection;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>
/// Registro de los servicios del cliente, común al host (prerender y circuito de Server) y a WebAssembly, para que los dos
/// <c>Program.cs</c> no diverjan.
/// </summary>
public static class RegistroServiciosCliente
{
    /// <param name="webAssembly">
    /// <c>true</c> en el <c>Program.cs</c> del cliente. En WebAssembly los servicios con caché son singleton (una instancia por
    /// pestaña): la persistencia de servicios los resuelve desde el contenedor raíz y con scoped falla al arrancar
    /// (<c>DirectScopedResolvedFromRootException</c>). En el host son scoped (una instancia por petición o por circuito).
    /// </param>
    /// <remarks>
    /// No registra <see cref="IReceptorCambiosEntidades"/>, que tiene una implementación distinta en cada lado: cada
    /// <c>Program.cs</c> registra la suya.
    /// </remarks>
    public static IServiceCollection AddServiciosCliente(this IServiceCollection services, bool webAssembly)
    {
        // Sincronización de la caché (ADR-T-0003): el id de la conexión vive lo mismo que los servicios con caché.
        if (webAssembly)
        {
            services.AddSingleton<ConexionSincronizacion>();
        }
        else
        {
            services.AddScoped<ConexionSincronizacion>();
        }

        services.AddTransient<InvalidadorCaches>();

        services.AddScoped<IUsuariosService, UsuariosService>();
        services.AddScoped<IMiCuentaService, MiCuentaService>();
        services.AddScoped<ICursosService, CursosService>();
        services.AddScoped<IVersionService, VersionService>();
        services.AddScoped<IClientLogsService, ClientLogsService>();

        services.AddScoped<IRondasService, RondasService>();

        // Con caché (IServicioConCache): el catálogo de verbos.
        if (webAssembly)
        {
            services.AddSingleton<IVerbosService, VerbosService>();
        }
        else
        {
            services.AddScoped<IVerbosService, VerbosService>();
        }

        services.AddTransient<IServicioConCache>(sp => (IServicioConCache)sp.GetRequiredService<IVerbosService>());

        // Un servicio con caché se registra singleton en WebAssembly y scoped
        // en el host, también como IServicioConCache (para vaciarlo al cerrar sesión y al recibir un aviso de sincronización) y
        // con RegisterPersistentService en el host. Ejemplo completo (IClientesService) en la rama
        // Estructura-código-inicial---Carga-brownfield:
        //
        //   if (webAssembly) services.AddSingleton<IClientesService, ClientesService>();
        //   else services.AddScoped<IClientesService, ClientesService>();
        //   services.AddTransient<IServicioConCache>(sp => (IServicioConCache)sp.GetRequiredService<IClientesService>());

        return services;
    }
}
