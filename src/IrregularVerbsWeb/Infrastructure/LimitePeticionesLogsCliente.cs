using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace IrregularVerbsWeb.InfrastructureWeb;

/// <summary>
/// Límite de peticiones de <c>ClientLogsController</c> (<c>/api/logs-cliente</c>), que es anónimo: sin él cualquiera podría
/// llenar las tablas de log. Ventana fija de un minuto con <c>LogsCliente:PeticionesPorMinuto</c> peticiones (60 por
/// defecto), contadas por usuario si hay sesión y por IP si no. Pasado el límite responde 429 sin cuerpo.
/// </summary>
public static class LimitePeticionesLogsCliente
{
    /// <summary>Nombre de la política de <c>AddRateLimiter</c> (<c>[EnableRateLimiting]</c> del controller).</summary>
    public const string Politica = "LogsCliente";

    private const int PeticionesPorMinutoPorDefecto = 60;

    /// <summary>Registra <c>AddRateLimiter</c> con la política <see cref="Politica"/>. Requiere <c>app.UseRateLimiter()</c>.</summary>
    public static IServiceCollection AddLimitePeticionesLogsCliente(this IServiceCollection services, IConfiguration configuracion)
    {
        int peticionesPorMinuto = Math.Max(configuracion.GetValue<int?>("LogsCliente:PeticionesPorMinuto") ?? PeticionesPorMinutoPorDefecto, 1);

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(Politica, contexto => RateLimitPartition.GetFixedWindowLimiter(
                Particion(contexto),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = peticionesPorMinuto,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                }));
        });
    }

    // UseRateLimiter va después de UseAuthorization: aquí ya está la persona de la cookie o del token Bearer.
    private static string Particion(HttpContext contexto)
        => contexto.User.Identity?.IsAuthenticated == true
            ? $"usuario:{contexto.User.Identity.Name}"
            : $"ip:{contexto.Connection.RemoteIpAddress}";
}
