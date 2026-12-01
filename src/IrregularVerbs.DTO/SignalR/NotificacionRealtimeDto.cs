using System;
using System.Collections.Generic;
using System.Text;

namespace IrregularVerbs.DTO.SignalR
{
    /// <summary>
    /// Contenido de una notificación en tiempo real. Se mantiene para proyectos que requieran comunicación en tiempo real (SignalR); inicialmente no se usa.
    /// </summary>
    public class NotificacionRealtimeDto
    {
        public long IdNotificacion { get; set; }

        public string Texto { get; set; } = "";


        public NotificacionOrigenDto Origen { get; set; }

        public DateTime FechaUtc { get; set; }

        public int? IdCliente { get; set; }

        public string ClienteNombre { get; set; } = "";

        public int? IdExpediente { get; set; }

        public string ExpedienteNombre { get; set; } = "";

        public int? IdTarea { get; set; }

        public string TareaNombre { get; set; } = "";

        public int? IdUsuario { get; set; }

        public string? CodigoTipoNotificacion { get; set; }


        public int Cantidad { get; set; } = 1;

        public int? IdProceso { get; set; }

        public int? IdLoteProceso { get; set; }
    }

    public enum NotificacionOrigenDto
    {
        Ninguno = 0,
        Cliente = 1,
        Tarea = 3,
    }
}