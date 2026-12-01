using System.Text.Json.Serialization;

namespace IrregularVerbs.DTO.Errores
{
    /// <summary>
    /// Detalle de error de una respuesta de la API. La propiedad <c>type</c> indica el tipo:
    /// <c>peticionInvalida</c> (error controlado) o <c>errorInesperado</c> (cualquier otro).
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(RespuestaPeticionInvalida), "peticionInvalida")]
    [JsonDerivedType(typeof(RespuestaError), "errorInesperado")]
    public abstract class ErrorApi
    {
    }
}
