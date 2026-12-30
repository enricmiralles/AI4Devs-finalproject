namespace IrregularVerbs.Domain.Rondas
{
    /// <summary>Verbo de una ronda. Entidad del agregado <see cref="Ronda"/>.</summary>
    public class RondaVerbo
    {
        // Constructor para EF Core.
        protected RondaVerbo()
        {
        }

        internal RondaVerbo(int verboId)
        {
            this.VerboId = verboId;
        }

        public int RondaId { get; private set; }

        public int VerboId { get; private set; }
    }
}
