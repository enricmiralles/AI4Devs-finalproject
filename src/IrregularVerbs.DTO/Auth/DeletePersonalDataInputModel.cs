using System.ComponentModel.DataAnnotations;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Auth;

namespace IrregularVerbs.DTO.Auth
{
    public class DeletePersonalDataInputModel
    {
        [DataType(DataType.Password)]
        [Display(Name = nameof(Res.Password), ResourceType = typeof(Res))]
        public string Password { get; set; } = "";
    }
}
