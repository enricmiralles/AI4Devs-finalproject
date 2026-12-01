using System.ComponentModel.DataAnnotations;
using IrregularVerbs.Shared;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Textos;

namespace IrregularVerbs.DTO.Clientes
{
    /// <summary>Un cliente, tal como lo devuelve <c>/api/clientes</c>.</summary>
    public class ClienteDTO
    {
        public long Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public EstadoCliente Estado { get; set; }
    }

    /// <summary>Petición de <c>POST /api/clientes</c> (alta) y <c>PUT /api/clientes/{id}</c> (edición).</summary>
    public class GuardarClienteRequest
    {
        [Display(Name = nameof(Res.ClientesNombreEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = nameof(Res.ClientesEstadoEtiqueta), ResourceType = typeof(Res))]
        public EstadoCliente Estado { get; set; } = EstadoCliente.Potencial;
    }
}
