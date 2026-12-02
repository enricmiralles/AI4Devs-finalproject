using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class ChangePasswordInputModel : SetPasswordInputModel
    {
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [DataType(DataType.Password)]
        [Display(Name = nameof(Res.CurrentPassword), ResourceType = typeof(Res))]
        public string OldPassword { get; set; } = "";
    }
}
