using IrregularVerbs.Domain.Common.Entities;

namespace IrregularVerbs.Domain.MensajesLog
{
    public class MensajeLog : IAggregateRoot<long>
    {
        public DateTime Fecha { get; private set; }

        public Shared.TipoAviso Tipo { get; private set; }

        public string Mensaje { get; private set; }

        public string? Usuario { get; private set; }

        public long Id { get; private set; }

        public MensajeLog(DateTime fecha, Shared.TipoAviso tipo, string mensaje, string? usuario)
        {
            Fecha = fecha;
            Tipo = tipo;
            Mensaje = mensaje;
            Usuario = usuario;
        }
    }
}
