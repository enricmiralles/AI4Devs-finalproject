using System.Collections.Generic;
using IrregularVerbs.Shared;

namespace IrregularVerbs.DTO.Verbos
{
    /// <summary>Un verbo del catálogo.</summary>
    public class VerboDTO
    {
        public int Id { get; set; }

        public FormaVerboDTO Infinitivo { get; set; } = new();

        public FormaVerboDTO PasadoSimple { get; set; } = new();

        public FormaVerboDTO Participio { get; set; } = new();

        /// <summary>Todas las traducciones válidas; exactamente una es la principal.</summary>
        public List<TraduccionVerboDTO> Traducciones { get; set; } = new();

        /// <summary>Ruta relativa de la imagen, o null si el verbo no tiene.</summary>
        public string? Imagen { get; set; }
    }

    /// <summary>Una forma verbal: una palabra o dos, obligatorias o alternativas.</summary>
    public class FormaVerboDTO
    {
        public string Palabra1 { get; set; } = string.Empty;

        public string? Palabra2 { get; set; }

        public CombinacionPalabras Combinacion { get; set; }
    }

    /// <summary>Una traducción válida de un verbo.</summary>
    public class TraduccionVerboDTO
    {
        public string Texto { get; set; } = string.Empty;

        /// <summary>La que se muestra como respuesta correcta y como pista.</summary>
        public bool EsPrincipal { get; set; }
    }
}
