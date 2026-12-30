using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>
    /// Corrección de una respuesta: su estado y sus puntos (de 0 a 1). La respuesta correcta la añade cada tipo de campo.
    /// No lleva ningún mensaje que explique el resultado.
    /// </summary>
    public abstract record CorreccionRespuesta(
        CampoVerbo Campo,
        ResultadoRespuesta Resultado,
        decimal Puntos);

    /// <summary>Corrección de una forma del verbo, con la forma correcta.</summary>
    public sealed record CorreccionForma(
        CampoVerbo Campo,
        ResultadoRespuesta Resultado,
        decimal Puntos,
        FormaVerbo RespuestaCorrecta)
        : CorreccionRespuesta(Campo, Resultado, Puntos);

    /// <summary>Corrección de la traducción, con la traducción del catálogo que se muestra como correcta.</summary>
    public sealed record CorreccionTraduccion(
        ResultadoRespuesta Resultado,
        decimal Puntos,
        string RespuestaCorrecta)
        : CorreccionRespuesta(CampoVerbo.Traduccion, Resultado, Puntos);
}
