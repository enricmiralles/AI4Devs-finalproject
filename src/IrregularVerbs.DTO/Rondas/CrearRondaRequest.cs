using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Textos;

namespace IrregularVerbs.DTO.Rondas
{
    /// <summary>Petición de <c>POST /api/cursos/{id}/rondas</c>.</summary>
    public class CrearRondaRequest
    {
        [Display(Name = nameof(Res.RondaNombreEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(100, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = nameof(Res.RondaFechaInicioEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        public DateOnly? FechaInicio { get; set; }

        [Display(Name = nameof(Res.RondaFechaFinEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        public DateOnly? FechaFin { get; set; }

        /// <summary>Opcional: sin valor, la prueba incluye todos los verbos.</summary>
        [Display(Name = nameof(Res.RondaMaximoEtiqueta), ResourceType = typeof(Res))]
        [Range(1, int.MaxValue, ErrorMessageResourceName = nameof(Err.Error_Entero1), ErrorMessageResourceType = typeof(Err))]
        public int? MaximoVerbosPrueba { get; set; }

        [MinLength(1, ErrorMessageResourceName = nameof(Err.Error_SinVerbos), ErrorMessageResourceType = typeof(Err))]
        public List<int> IdsVerbos { get; set; } = new();
    }
}
