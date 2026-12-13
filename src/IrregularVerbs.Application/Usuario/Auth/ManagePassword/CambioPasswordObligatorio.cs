using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePassword
{
    internal static class CambioPasswordObligatorio
    {
        /// <summary>
        /// True si la cuenta tiene la marca de cambio obligatorio y puede entrar (activa, con el correo confirmado si se exige
        /// y sin bloqueo): si no, cambiarle la contraseña no tiene sentido y no debe tocarse.
        /// </summary>
        public static async Task<bool> PuedeCambiarAsync(
            UserManager<UsuarioDominio> userManager, SignInManager<UsuarioDominio> signInManager, UsuarioDominio cuenta)
        {
            return cuenta.DebeCambiarPassword
                && await signInManager.CanSignInAsync(cuenta)
                && !await userManager.IsLockedOutAsync(cuenta);
        }
    }
}
