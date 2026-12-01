namespace IrregularVerbs.DTO.Errores
{
    /// <summary>
    /// Error inesperado (<c>error.type = "errorInesperado"</c>). No lleva detalle técnico: el identificador con el que se
    /// registró la petición va en <c>requestId</c> de la respuesta (<c>RespuestaApi</c>).
    /// </summary>
    public class RespuestaError : ErrorApi
    {
    }
}
