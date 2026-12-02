using System.Collections.Concurrent;
using IrregularVerbs.DTO.SignalR;
using Microsoft.Extensions.Logging;

namespace IrregularVerbs.Infrastructure.SincronizacionCache
{
    /// <summary>
    /// Canal en memoria (singleton) con el que <see cref="NotificadorCambiosEntidades"/> avisa de los cambios a los circuitos de
    /// Blazor Server de este proceso. Un circuito ya se ejecuta en el servidor: no necesita conectarse al hub de SignalR. Cada
    /// suscriptor se identifica con el mismo valor que envía en la cabecera
    /// <see cref="ContratoSincronizacionCache.CabeceraConexion"/>, para no recibir sus propios cambios.
    /// </summary>
    public sealed class CanalCambiosEntidadesLocal
    {
        private readonly ConcurrentDictionary<string, Action<CambioEntidadDto>> suscriptores = new();
        private readonly ILogger<CanalCambiosEntidadesLocal> logger;

        public CanalCambiosEntidadesLocal(ILogger<CanalCambiosEntidadesLocal> logger)
        {
            this.logger = logger;
        }

        /// <summary>Suscribe una conexión. Se deja de recibir al liberar el valor devuelto.</summary>
        public IDisposable Suscribir(string idConexion, Action<CambioEntidadDto> alRecibir)
        {
            ArgumentException.ThrowIfNullOrEmpty(idConexion);
            ArgumentNullException.ThrowIfNull(alRecibir);

            this.suscriptores[idConexion] = alRecibir;

            return new Suscripcion(this, idConexion);
        }

        /// <summary>Avisa a todos los suscriptores salvo a <paramref name="idConexionOrigen"/>.</summary>
        public void Publicar(CambioEntidadDto cambio, string? idConexionOrigen)
        {
            foreach (var (idConexion, alRecibir) in this.suscriptores)
            {
                if (idConexion == idConexionOrigen)
                {
                    continue;
                }

                try
                {
                    alRecibir(cambio);
                }
                catch (Exception ex)
                {
                    // Un suscriptor que falla no impide avisar a los demás.
                    this.logger.LogWarning(ex, "Error al avisar del cambio de {Entidad} {Id} a la conexión {Conexion}.", cambio.Entidad, cambio.Id, idConexion);
                }
            }
        }

        private sealed class Suscripcion(CanalCambiosEntidadesLocal canal, string idConexion) : IDisposable
        {
            public void Dispose() => canal.suscriptores.TryRemove(idConexion, out _);
        }
    }
}
