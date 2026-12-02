using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios
{
    /// <summary>Utilidades comunes de los commands de administración de usuarios.</summary>
    internal static class CuentaAdministrada
    {
        /// <summary>La cuenta indicada, o <c>UsuarioNoEncontrado</c> si no existe.</summary>
        public static async Task<UsuarioDominio> ObtenerAsync(UserManager<UsuarioDominio> userManager, int idUsuario)
        {
            return await userManager.FindByIdAsync(idUsuario.ToString())
                ?? throw new ValidationException("UsuarioNoEncontrado", string.Empty, null);
        }

        /// <summary>Un fallo de Identity al actualizar la cuenta: la clave da el contexto y el detalle va como texto alternativo.</summary>
        public static void Comprobar(IdentityResult resultado)
        {
            if (!resultado.Succeeded)
            {
                throw new ValidationException("UsuarioNoActualizado", string.Join(Environment.NewLine, resultado.Errors.Select(e => e.Description)), null);
            }
        }
    }
}
