using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class RegisterInputModel
    {
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [EmailAddress(ErrorMessageResourceName = nameof(Err.Error_Email), ErrorMessageResourceType = typeof(Err))]
        // El correo es el nombre de usuario: sin acentos ni otros caracteres que Identity no admite (NombreUsuario).
        [RegularExpression(IrregularVerbs.Shared.NombreUsuario.Patron, ErrorMessageResourceName = nameof(Err.Error_SinAcentos), ErrorMessageResourceType = typeof(Err))]
        [Display(Name = nameof(Res.Email), ResourceType = typeof(Res))]
        public string Email { get; set; } = "";

        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [StringLength(100, MinimumLength = 6, ErrorMessageResourceName = nameof(Err.MinMaxValidation), ErrorMessageResourceType = typeof(Err))]
        [DataType(DataType.Password)]
        [Display(Name = nameof(Res.Password), ResourceType = typeof(Res))]
        public string Password { get; set; } = "";

        [DataType(DataType.Password)]
        [Display(Name = nameof(Res.ConfirmPassword), ResourceType = typeof(Res))]
        [Compare("Password", ErrorMessageResourceName = nameof(Err.CompararPassword), ErrorMessageResourceType = typeof(Err))]
        public string ConfirmPassword { get; set; } = "";
    }
}
