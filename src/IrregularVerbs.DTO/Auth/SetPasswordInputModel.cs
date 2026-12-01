using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class SetPasswordInputModel
    {
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [StringLength(100, MinimumLength = 6, ErrorMessageResourceName = nameof(Err.MinMaxValidation), ErrorMessageResourceType = typeof(Err))]
        [DataType(DataType.Password)]
        [Display(Name = nameof(Res.NewPassword), ResourceType = typeof(Res))]
        public string NewPassword { get; set; } = "";

        [DataType(DataType.Password)]
        [Display(Name = nameof(Res.ConfirmPassword), ResourceType = typeof(Res))]
        [Compare("NewPassword", ErrorMessageResourceName = nameof(Err.CompararPassword), ErrorMessageResourceType = typeof(Err))]
        public string ConfirmPassword { get; set; } = "";
    }
}
