using IrregularVerbs.Domain.Common.Events;

namespace IrregularVerbs.Domain.Usuario.Events
{
    /// <summary>
    /// Se va a borrar una cuenta. Inicialmente no hay ningún handler: un agregado con una relación real con la cuenta (no
    /// de trazabilidad) lo atiende para rechazar el borrado con su propia clave.
    /// </summary>
    public class UsuarioEliminadoEvent : DomainEvent
    {
        public UsuarioEliminadoEvent(int idUsuario, string? userName)
        {
            this.IdUsuario = idUsuario;
            this.UserName = userName;
        }

        public int IdUsuario { get; }

        public string? UserName { get; }
    }
}
