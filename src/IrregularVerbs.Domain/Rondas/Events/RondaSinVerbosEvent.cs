using IrregularVerbs.Domain.Common.Events;

namespace IrregularVerbs.Domain.Rondas.Events
{
    /// <summary>La retirada de verbos desactivados ha dejado la ronda sin ninguno.</summary>
    public class RondaSinVerbosEvent(int rondaId) : DomainEvent
    {
        public int RondaId { get; } = rondaId;
    }
}
