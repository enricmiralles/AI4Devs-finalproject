using IrregularVerbs.Domain.Common.Events;

namespace IrregularVerbs.Domain.Rondas.Events
{
    /// <summary>Quien edita la ronda ha cambiado su lista de verbos.</summary>
    public class VerbosRondaCambiadosEvent(int rondaId) : DomainEvent
    {
        public int RondaId { get; } = rondaId;
    }
}
