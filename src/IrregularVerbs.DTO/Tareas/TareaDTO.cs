using System.ComponentModel.DataAnnotations;
using IrregularVerbs.Shared;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Textos;

namespace IrregularVerbs.DTO.Tareas
{
    /// <summary>Una tarea, tal como la devuelve <c>/api/tareas</c>.</summary>
    public class TareaDTO
    {
        public long Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public EstadoTarea Estado { get; set; }

        public long IdCliente { get; set; }
    }

    /// <summary>Petición de <c>POST /api/tareas</c> (alta) y <c>PUT /api/tareas/{id}</c> (edición).</summary>
    public class GuardarTareaRequest
    {
        [Display(Name = nameof(Res.TareasNombreEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = nameof(Res.TareasEstadoEtiqueta), ResourceType = typeof(Res))]
        public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;

        /// <summary>Cliente asignado. Un valor sin elegir (0) se trata como obligatorio.</summary>
        [Display(Name = nameof(Res.TareasClienteEtiqueta), ResourceType = typeof(Res))]
        [Range(1, long.MaxValue, ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        public long IdCliente { get; set; }
    }
}
