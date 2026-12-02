using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IrregularVerbs.DTO.Errores
{

    public enum RespuestaPeticionInvalidaAccion
    {
        Mensaje, Recargar
    }

    public class RespuestaPeticionInvalida : ErrorApi
    {
        [JsonPropertyName("codigoError")]
        public string CodigoError { get; set; }

        [JsonPropertyName("mensaje")]
        public string Mensaje { get; set; }

        [JsonPropertyName("accion")]
        public RespuestaPeticionInvalidaAccion Accion { get; set; }


        public RespuestaPeticionInvalida()
        {
            
        }

        public RespuestaPeticionInvalida(RespuestaPeticionInvalidaAccion accion, string CodigoError, string Mensaje)
        {
            this.Accion = accion;
            this.CodigoError = CodigoError;
            this.Mensaje = Mensaje;
        }
    }
}
