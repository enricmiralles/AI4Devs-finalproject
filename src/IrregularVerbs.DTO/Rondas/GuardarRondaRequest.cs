using System.Collections.Generic;

namespace IrregularVerbs.DTO.Rondas
{
    /// <summary>Petición de <c>PUT /api/rondas/{id}</c>.</summary>
    public class GuardarRondaRequest : DatosRondaRequest
    {
        /// <summary>
        /// La lista completa. No se exige ninguno aquí: una ronda que ya estaba sin verbos puede cambiar sus datos, así que
        /// la regla la aplica el dominio.
        /// </summary>
        public List<int> IdsVerbos { get; set; } = new();

        /// <summary>Ya se ha visto el aviso de lo que se pierde al guardar.</summary>
        public bool Confirmado { get; set; }
    }
}
