using IrregularVerbs.Domain.Common.Entities;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Verbos
{
    /// <summary>Verbo irregular del catálogo común de la plataforma.</summary>
    public class Verbo : IAggregateRoot<int>
    {
        private readonly List<FormaVerbo> formas = new();
        private readonly List<TraduccionVerbo> traducciones = new();

        // Constructor para EF Core.
        protected Verbo()
        {
        }

        /// <summary>
        /// Crea un verbo activo. La primera traducción es la principal. El dominio no lee el reloj: la fecha (UTC) la
        /// informa quien lo crea.
        /// </summary>
        public Verbo(
            FormaVerbo infinitivo,
            FormaVerbo pasadoSimple,
            FormaVerbo participio,
            IEnumerable<string> traducciones,
            DateTime fechaModificacion,
            string? imagen = null,
            string? modificadoPor = null)
        {
            if (infinitivo?.Forma != CampoVerbo.Infinitivo
                || pasadoSimple?.Forma != CampoVerbo.PasadoSimple
                || participio?.Forma != CampoVerbo.Participio)
            {
                throw new ValidationException("VerboFormaNoValida", string.Empty, null);
            }

            List<TraduccionVerbo> nuevas = (traducciones ?? [])
                .Select((texto, indice) => new TraduccionVerbo(texto, esPrincipal: indice == 0))
                .ToList();

            if (nuevas.Count == 0)
            {
                throw new ValidationException("VerboTraduccionObligatoria", string.Empty, null);
            }

            if (nuevas.Select(t => t.Texto).Distinct(StringComparer.OrdinalIgnoreCase).Count() != nuevas.Count)
            {
                throw new ValidationException("VerboTraduccionRepetida", string.Empty, null);
            }

            this.formas.AddRange([infinitivo, pasadoSimple, participio]);
            this.traducciones.AddRange(nuevas);
            this.Activo = true;
            this.Imagen = imagen;
            this.FechaModificacion = fechaModificacion;
            this.ModificadoPor = modificadoPor;
        }

        public int Id { get; private set; }

        /// <summary>Un verbo desactivado no se puede añadir a las rondas.</summary>
        public bool Activo { get; private set; }

        /// <summary>Nombre del fichero de la imagen, o null si no tiene.</summary>
        public string? Imagen { get; private set; }

        public DateTime FechaModificacion { get; private set; }

        public string? ModificadoPor { get; private set; }

        public IReadOnlyCollection<FormaVerbo> Formas => this.formas;

        public IReadOnlyCollection<TraduccionVerbo> Traducciones => this.traducciones;

        public FormaVerbo Infinitivo => this.Forma(CampoVerbo.Infinitivo);

        public FormaVerbo PasadoSimple => this.Forma(CampoVerbo.PasadoSimple);

        public FormaVerbo Participio => this.Forma(CampoVerbo.Participio);

        /// <summary>
        /// La traducción que se muestra como respuesta correcta y como pista: la marcada como principal. Sin ninguna
        /// marcada, la primera que se añadió (la de menor id); con varias marcadas, la primera de ellas.
        /// </summary>
        public TraduccionVerbo? TraduccionPrincipal => this.traducciones
            .OrderByDescending(t => t.EsPrincipal)
            .ThenBy(t => t.Id)
            .FirstOrDefault();

        private FormaVerbo Forma(CampoVerbo forma) => this.formas.Single(f => f.Forma == forma);
    }
}
