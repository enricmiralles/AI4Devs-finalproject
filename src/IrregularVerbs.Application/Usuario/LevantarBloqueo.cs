using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.Usuario
{
    /// <summary>
    /// Levanta el bloqueo temporal de una cuenta (el de los intentos fallidos) y pone a cero el recuento de intentos, para que la
    /// persona pueda entrar enseguida. Es el único sitio que lo hace: lo usan el desbloqueo del Administrador, restablecer la
    /// contraseña (el Administrador o el enlace de recuperación) y, cuando existan, reactivar la cuenta y fijar su contraseña
    /// (E01-HU02: R6 y R8). Se invoca dentro de la transacción del command, después del cambio que lo justifica.
    /// </summary>
    public static class LevantarBloqueo
    {
        /// <summary>El primer fallo de Identity, o el éxito si se levantó el bloqueo y se reinició el recuento.</summary>
        public static async Task<IdentityResult> AplicarAsync(UserManager<UsuarioDominio> userManager, UsuarioDominio cuenta)
        {
            var fin = await userManager.SetLockoutEndDateAsync(cuenta, null);

            return fin.Succeeded ? await userManager.ResetAccessFailedCountAsync(cuenta) : fin;
        }
    }
}
