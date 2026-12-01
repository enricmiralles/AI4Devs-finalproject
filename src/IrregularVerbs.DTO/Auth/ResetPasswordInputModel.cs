using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class ResetPasswordInputModel : RegisterInputModel
    {
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [Display(Name = nameof(Res.Code), ResourceType = typeof(Res))]
        public string Code { get; set; } = "";
    }
}
