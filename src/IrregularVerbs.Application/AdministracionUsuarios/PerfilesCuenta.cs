using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios
{
    /// <summary>
    /// Cambio de los perfiles (roles) de una cuenta, que <c>EditarUsuarioCommand</c> aplica junto con los datos (E01-HU09, E01-HU18,
    /// E01-HU14 R13). Se hace en dos pasos para comprobar todas las reglas antes de escribir nada: <see cref="PrepararAsync"/> y
    /// <see cref="AplicarAsync"/>.
    /// </summary>
    internal static class PerfilesCuenta
    {
        /// <summary>Perfiles que hay que asignar y retirar a una cuenta para que tenga el conjunto pedido.</summary>
        public sealed class Cambio
        {
            public static readonly Cambio Ninguno = new(new List<string>(), new List<string>());

            public Cambio(List<string> aAsignar, List<string> aRetirar)
            {
                this.AAsignar = aAsignar;
                this.ARetirar = aRetirar;
            }

            public List<string> AAsignar { get; }

            public List<string> ARetirar { get; }

            public bool Cambia => this.AAsignar.Count > 0 || this.ARetirar.Count > 0;
        }

        /// <summary>
        /// Calcula el cambio para que la cuenta tenga exactamente <paramref name="roles"/> y comprueba las reglas, sin escribir nada:
        /// un perfil desconocido rechaza todo (<c>RolDesconocido</c>), el Administrador no se quita el suyo propio
        /// (<c>RolAdministradorPropio</c>) y al quitar el de administrador tiene que quedar otra cuenta administradora activa
        /// (E01-HU18 RN7), con los datos de la BD y no con la sesión de quien actúa. Con <c>null</c> no se toca ningún perfil.
        /// </summary>
        public static async Task<Cambio> PrepararAsync(
            UserManager<UsuarioDominio> userManager,
            ICurrentUser currentUser,
            UsuarioDominio cuenta,
            IReadOnlyCollection<string>? roles,
            CancellationToken cancellationToken)
        {
            if (roles is null)
            {
                return Cambio.Ninguno;
            }

            // Cada rol pedido se lleva a su nombre canónico (sin distinguir mayúsculas); uno desconocido rechaza todo.
            List<string> deseados = RolesSolicitados.Normalizar(roles);

            IList<string> actuales = await userManager.GetRolesAsync(cuenta);

            List<string> aAsignar = deseados.Where(r => !actuales.Contains(r, StringComparer.OrdinalIgnoreCase)).ToList();
            List<string> aRetirar = actuales.Where(r => !deseados.Contains(r, StringComparer.OrdinalIgnoreCase)).ToList();

            bool quitaAdministrador = aRetirar.Contains(nameof(Rol.Administrador), StringComparer.OrdinalIgnoreCase);

            if (quitaAdministrador && cuenta.Id == await currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("RolAdministradorPropio", string.Empty, null);
            }

            if (quitaAdministrador)
            {
                await CuentaAdministrada.ComprobarQuedaAdministradorActivoAsync(userManager, cuenta);
            }

            return new Cambio(aAsignar, aRetirar);
        }

        /// <summary>
        /// Aplica el cambio. Si hay alguno renueva el sello de seguridad, así que las sesiones de la cuenta se cierran (ver
        /// "Revocación de sesiones") y la persona tiene los perfiles nuevos al volver a entrar (E01-HU09 R3); sin cambios no se toca
        /// nada. <paramref name="renovarSello"/> es <c>false</c> si el mismo guardado ya lo renueva (cambio de correo).
        /// </summary>
        public static async Task AplicarAsync(UserManager<UsuarioDominio> userManager, UsuarioDominio cuenta, Cambio cambio, bool renovarSello = true)
        {
            if (cambio.ARetirar.Count > 0)
            {
                CuentaAdministrada.Comprobar(await userManager.RemoveFromRolesAsync(cuenta, cambio.ARetirar));
            }

            if (cambio.AAsignar.Count > 0)
            {
                CuentaAdministrada.Comprobar(await userManager.AddToRolesAsync(cuenta, cambio.AAsignar));
            }

            if (cambio.Cambia && renovarSello)
            {
                CuentaAdministrada.Comprobar(await userManager.UpdateSecurityStampAsync(cuenta));
            }
        }
    }
}
