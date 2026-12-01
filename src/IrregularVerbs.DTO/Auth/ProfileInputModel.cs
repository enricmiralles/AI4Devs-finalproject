using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class ProfileInputModel
    {
        [Phone(ErrorMessageResourceName = nameof(Err.Error_Phone), ErrorMessageResourceType = typeof(Err))]
        [Display(Name = nameof(Res.PhoneNumber), ResourceType = typeof(Res))]
        public string? PhoneNumber { get; set; }
    }
}
