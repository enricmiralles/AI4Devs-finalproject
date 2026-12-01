using System.Net;
using System.Text.Json.Serialization;
using IrregularVerbs.DTO.Errores;

namespace IrregularVerbs.DTO.Respuestas
{
    /// <summary>
    /// Envoltorio común de toda respuesta con cuerpo de la API propia (<c>/api/*</c>) que no devuelve datos.
    /// </summary>
    public class RespuestaApi
    {
        /// <summary><c>true</c> solo si la operación se ha completado.</summary>
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        /// <summary>Identificador de la petición: el mismo con el que el servidor la registra en el log.</summary>
        [JsonPropertyName("requestId")]
        public string? RequestId { get; set; }

        /// <summary>Detalle del error; solo en las respuestas con <c>success = false</c>.</summary>
        [JsonPropertyName("error")]
        public ErrorApi? Error { get; set; }

        /// <summary>
        /// Código HTTP de la respuesta (<c>null</c> si la llamada no llegó al servidor). Solo lo informa el servicio del
        /// cliente: no viaja por la red.
        /// </summary>
        [JsonIgnore]
        public HttpStatusCode? StatusCode { get; set; }

        /// <summary>
        /// Mensaje de error ya traducido al idioma de la persona. Solo lo informa el servicio del cliente: no viaja por la red.
        /// </summary>
        [JsonIgnore]
        public string Mensaje { get; set; } = "";
    }

    /// <summary>
    /// Envoltorio común de toda respuesta con cuerpo de la API propia (<c>/api/*</c>) que devuelve datos.
    /// </summary>
    /// <typeparam name="T">Tipo de los datos devueltos.</typeparam>
    public class RespuestaApi<T> : RespuestaApi
    {
        /// <summary>Datos de la operación; solo en las respuestas correctas.</summary>
        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }
}
