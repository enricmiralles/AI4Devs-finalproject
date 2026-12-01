using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class LoginWith2faInputModel
    {
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [StringLength(7, MinimumLength = 6, ErrorMessageResourceName = nameof(Err.MinMaxValidation), ErrorMessageResourceType = typeof(Err))]
        [DataType(DataType.Text)]
        [Display(Name = nameof(Res.AuthenticatorCode), ResourceType = typeof(Res))]
        public string? TwoFactorCode { get; set; }

        [Display(Name = nameof(Res.RememberMachine), ResourceType = typeof(Res))]
        public bool RememberMachine { get; set; }
    }
}
