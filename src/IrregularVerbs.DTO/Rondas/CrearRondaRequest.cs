using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;

namespace IrregularVerbs.DTO.Rondas
{
    /// <summary>Petición de <c>POST /api/cursos/{id}/rondas</c>.</summary>
    public class CrearRondaRequest : DatosRondaRequest
    {
        [MinLength(1, ErrorMessageResourceName = nameof(Err.Error_SinVerbos), ErrorMessageResourceType = typeof(Err))]
        public List<int> IdsVerbos { get; set; } = new();
    }
}
