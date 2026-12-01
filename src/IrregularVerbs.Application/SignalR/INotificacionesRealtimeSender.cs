using System.Threading;
using System.Threading.Tasks;

using IrregularVerbs.DTO.SignalR;


namespace IrregularVerbs.Application.SignalR
{
    /// <summary>
    /// Envío de notificaciones en tiempo real a un usuario. Se mantiene para proyectos que requieran comunicación en tiempo real (SignalR); inicialmente no se usa.
    /// </summary>
    public interface INotificacionesRealtimeSender
    {
        Task<bool> TrySendToUserAsync(string username, NotificacionRealtimeDto dto, CancellationToken ct = default);
    }
}