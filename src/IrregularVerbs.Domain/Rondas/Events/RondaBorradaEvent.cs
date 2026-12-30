using IrregularVerbs.Domain.Common.Events;

namespace IrregularVerbs.Domain.Rondas.Events
{
    /// <summary>Se va a borrar la ronda: se publica antes de guardar.</summary>
    public class RondaBorradaEvent(int rondaId) : DomainEvent
    {
        public int RondaId { get; } = rondaId;
    }
}
