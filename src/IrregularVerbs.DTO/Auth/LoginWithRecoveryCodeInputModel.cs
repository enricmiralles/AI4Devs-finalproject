using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class LoginWithRecoveryCodeInputModel
    {
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [DataType(DataType.Text)]
        [Display(Name = nameof(Res.RecoveryCode), ResourceType = typeof(Res))]
        public string RecoveryCode { get; set; } = "";
    }
}
