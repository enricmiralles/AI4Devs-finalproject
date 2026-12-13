using System.Globalization;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.Usuario.Auth.PasswordRecovery
{
    /// <summary>
    /// Registro del último enlace de recuperación enviado a una cuenta (E01-HU04, R9), en <c>AspNetUserTokens</c>: fecha UTC del
    /// envío y sello de seguridad de ese momento. El enlace está vigente mientras no haya caducado y el sello siga siendo el
    /// mismo: usarlo, restablecer la contraseña por otra vía o cambiar el correo renuevan el sello y lo invalidan.
    /// </summary>
    internal static class EnlaceRecuperacionVigente
    {
        private const string Proveedor = "[IrregularVerbs]";
        private const string Nombre = "RecuperacionPassword";
        private const char Separador = '|';

        public static async Task RegistrarAsync(UserManager<UsuarioDominio> userManager, UsuarioDominio cuenta, DateTimeOffset envio)
        {
            var sello = await userManager.GetSecurityStampAsync(cuenta);
            var valor = envio.UtcTicks.ToString(CultureInfo.InvariantCulture) + Separador + sello;
            await userManager.SetAuthenticationTokenAsync(cuenta, Proveedor, Nombre, valor);
        }

        public static async Task<bool> EstaVigenteAsync(
            UserManager<UsuarioDominio> userManager, UsuarioDominio cuenta, DateTimeOffset ahora, TimeSpan duracion)
        {
            var valor = await userManager.GetAuthenticationTokenAsync(cuenta, Proveedor, Nombre);
            var partes = valor?.Split(Separador, 2);
            if (partes is not { Length: 2 } || !long.TryParse(partes[0], NumberStyles.None, CultureInfo.InvariantCulture, out var ticks))
            {
                return false;
            }

            var envio = new DateTimeOffset(ticks, TimeSpan.Zero);

            return ahora < envio + duracion && partes[1] == await userManager.GetSecurityStampAsync(cuenta);
        }

        public static Task BorrarAsync(UserManager<UsuarioDominio> userManager, UsuarioDominio cuenta) =>
            userManager.RemoveAuthenticationTokenAsync(cuenta, Proveedor, Nombre);
    }
}
