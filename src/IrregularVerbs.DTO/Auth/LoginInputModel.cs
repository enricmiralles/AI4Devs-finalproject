using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace IrregularVerbs.DTO.Auth
{
    public class LoginInputModel
    {
        [Display(Name = nameof(IrregularVerbs.Idioma.Recursos.Auth.Usuario), ResourceType = typeof(IrregularVerbs.Idioma.Recursos.Auth))]
        [Required(ErrorMessageResourceName = nameof(IrregularVerbs.Idioma.Recursos.Errores.Error_Required), ErrorMessageResourceType = typeof(IrregularVerbs.Idioma.Recursos.Errores))]
        [EmailAddress(ErrorMessageResourceName = nameof(IrregularVerbs.Idioma.Recursos.Errores.Error_Email), ErrorMessageResourceType = typeof(IrregularVerbs.Idioma.Recursos.Errores))]
        public string Email { get; set; } = "";

        [Display(Name = nameof(IrregularVerbs.Idioma.Recursos.Auth.Password), ResourceType = typeof(IrregularVerbs.Idioma.Recursos.Auth))]
        [Required(ErrorMessageResourceName = nameof(IrregularVerbs.Idioma.Recursos.Errores.Error_Required), ErrorMessageResourceType = typeof(IrregularVerbs.Idioma.Recursos.Errores))]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Display(Name = nameof(IrregularVerbs.Idioma.Recursos.Auth.RememberMe), ResourceType = typeof(IrregularVerbs.Idioma.Recursos.Auth))]
        public bool RememberMe { get; set; }

    }
}
