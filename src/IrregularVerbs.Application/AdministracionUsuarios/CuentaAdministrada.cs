using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared;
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

        /// <summary>
        /// El Administrador no gestiona su propia cuenta con estas acciones (E01-HU14 RN6, E01-HU15 RN6): <c>UsuarioNoPuedeGestionarSuCuenta</c>.
        /// Se comprueba antes que cualquier otra regla.
        /// </summary>
        public static async Task RechazarCuentaPropiaAsync(ICurrentUser currentUser, int idUsuario, CancellationToken cancellationToken)
        {
            if (idUsuario == await currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("UsuarioNoPuedeGestionarSuCuenta", string.Empty, null);
            }
        }

        /// <summary>
        /// Al retirar a <paramref name="cuenta"/> del conjunto de administradores activos (quitarle el perfil o desactivarla) tiene
        /// que quedar al menos otra cuenta administradora activa (E01-HU18 RN7, E01-HU13 RN5): <c>SinAdministradorActivo</c>. Se
        /// comprueba con los datos de la BD y no con la sesión de quien actúa, que puede estar desposeído o desactivado ya. Los
        /// commands que la usan se ejecutan serializables, para que dos retiradas simultáneas no dejen la plataforma sin ninguna.
        /// </summary>
        public static async Task ComprobarQuedaAdministradorActivoAsync(UserManager<UsuarioDominio> userManager, UsuarioDominio cuenta)
        {
            IList<UsuarioDominio> administradores = await userManager.GetUsersInRoleAsync(nameof(Rol.Administrador));

            if (!administradores.Any(a => a.Id != cuenta.Id && a.Activa))
            {
                throw new ValidationException("SinAdministradorActivo", string.Empty, null);
            }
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
