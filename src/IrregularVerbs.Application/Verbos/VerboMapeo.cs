using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Verbos;

namespace IrregularVerbs.Application.Verbos
{
    /// <summary>Mapeo del agregado <see cref="Verbo"/> a su DTO.</summary>
    public static class VerboMapeo
    {
        /// <summary>Carpeta de las imágenes del catálogo, relativa a la raíz del sitio.</summary>
        public const string CarpetaImagenes = "imagenes/verbos/";

        public static VerboDTO ADto(this Verbo verbo)
        {
            // La principal la decide el dominio, no la marca guardada de cada traducción.
            TraduccionVerbo? principal = verbo.TraduccionPrincipal;

            return new VerboDTO
            {
                Id = verbo.Id,
                Infinitivo = ADto(verbo.Infinitivo),
                PasadoSimple = ADto(verbo.PasadoSimple),
                Participio = ADto(verbo.Participio),
                Traducciones = verbo.Traducciones
                    .OrderBy(t => t.Id)
                    .Select(t => new TraduccionVerboDTO { Texto = t.Texto, EsPrincipal = ReferenceEquals(t, principal) })
                    .ToList(),
                Imagen = string.IsNullOrWhiteSpace(verbo.Imagen) ? null : CarpetaImagenes + verbo.Imagen,
            };
        }

        private static FormaVerboDTO ADto(FormaVerbo forma) => new()
        {
            Palabra1 = forma.Palabra1,
            Palabra2 = forma.Palabra2,
            Combinacion = forma.Combinacion,
        };
    }
}
