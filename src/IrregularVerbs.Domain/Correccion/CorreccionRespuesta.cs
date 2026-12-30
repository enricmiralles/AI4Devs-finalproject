using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>
    /// Corrección de una respuesta: su estado, sus puntos (de 0 a 1) y la respuesta correcta. No lleva ningún mensaje que
    /// explique el resultado.
    /// </summary>
    public sealed record CorreccionRespuesta(
        CampoVerbo Campo,
        ResultadoRespuesta Resultado,
        decimal Puntos,
        FormaVerbo RespuestaCorrecta);
}
