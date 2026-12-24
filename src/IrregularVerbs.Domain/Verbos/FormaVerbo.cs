using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Verbos
{
    /// <summary>Una de las tres formas de un verbo (infinitivo, pasado simple o participio).</summary>
    public class FormaVerbo
    {
        public const int PalabraLongitudMaxima = 50;

        // Constructor para EF Core.
        protected FormaVerbo()
        {
        }

        public FormaVerbo(CampoVerbo forma, string palabra1, string? palabra2 = null, CombinacionPalabras combinacion = CombinacionPalabras.Una)
        {
            if (forma is not (CampoVerbo.Infinitivo or CampoVerbo.PasadoSimple or CampoVerbo.Participio)
                || !Enum.IsDefined(combinacion))
            {
                throw FormaNoValida();
            }

            string primera = Validar(palabra1);
            string? segunda = string.IsNullOrWhiteSpace(palabra2) ? null : Validar(palabra2);

            // Una sola palabra no tiene segunda; las otras dos combinaciones la necesitan.
            if ((combinacion == CombinacionPalabras.Una) != (segunda is null))
            {
                throw FormaNoValida();
            }

            if (segunda is not null && string.Equals(primera, segunda, StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException("VerboFormaPalabrasRepetidas", string.Empty, null);
            }

            this.Forma = forma;
            this.Palabra1 = primera;
            this.Palabra2 = segunda;
            this.Combinacion = combinacion;
        }

        public CampoVerbo Forma { get; private set; }

        public string Palabra1 { get; private set; } = string.Empty;

        public string? Palabra2 { get; private set; }

        public CombinacionPalabras Combinacion { get; private set; }

        private static string Validar(string? palabra)
        {
            string limpia = palabra?.Trim() ?? string.Empty;

            // Solo letras sin acentos: ni números ni signos.
            if (limpia.Length == 0 || limpia.Length > PalabraLongitudMaxima || !limpia.All(char.IsAsciiLetter))
            {
                throw FormaNoValida();
            }

            return limpia;
        }

        private static ValidationException FormaNoValida() => new("VerboFormaNoValida", string.Empty, null);
    }
}
