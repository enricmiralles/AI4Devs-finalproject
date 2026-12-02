using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class ChangeEmailInputModel
    {
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [EmailAddress(ErrorMessageResourceName = nameof(Err.Error_Email), ErrorMessageResourceType = typeof(Err))]
        [Display(Name = nameof(Res.NewEmail), ResourceType = typeof(Res))]
        public string? NewEmail { get; set; }
    }
}
