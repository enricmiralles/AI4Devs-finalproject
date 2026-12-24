using System.Text;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Verbos
{
    /// <summary>Una traducción válida de un verbo, en castellano o en catalán, sin indicar el idioma.</summary>
    public class TraduccionVerbo
    {
        public const int TextoLongitudMaxima = 100;

        // Constructor para EF Core.
        protected TraduccionVerbo()
        {
        }

        internal TraduccionVerbo(string texto, bool esPrincipal)
        {
            this.Texto = Validar(texto);
            this.EsPrincipal = esPrincipal;
        }

        public int Id { get; private set; }

        public string Texto { get; private set; } = string.Empty;

        /// <summary>
        /// Marca guardada. Para saber cuál es la principal de un verbo se usa <see cref="Verbo.TraduccionPrincipal"/>, que
        /// cubre que no haya ninguna marcada o que haya varias.
        /// </summary>
        public bool EsPrincipal { get; private set; }

        private static string Validar(string? texto)
        {
            // Forma compuesta: una letra acentuada escrita como letra más acento se trata como una sola letra.
            string limpio = (texto?.Trim() ?? string.Empty).Normalize(NormalizationForm.FormC);

            if (limpio.Length > TextoLongitudMaxima
                || !limpio.Any(char.IsLetter)
                || !limpio.All(c => char.IsLetter(c) || c is ' ' or '-' or '\'' or '·'))
            {
                throw new ValidationException("VerboTraduccionNoValida", string.Empty, null);
            }

            return limpio;
        }
    }
}
