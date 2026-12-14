using System.Globalization;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    /// <summary>
    /// Registro del último enlace de confirmación del correo enviado a una cuenta (E01-HU17, R2 y R3), en <c>AspNetUserTokens</c>:
    /// fecha UTC del envío y sello de seguridad de ese momento. El enlace está vigente mientras no haya caducado y el sello siga
    /// siendo el mismo: reenviarlo, usarlo, cambiar el correo o la contraseña renuevan el sello y lo invalidan. Se registra
    /// <b>después</b> de enviar el correo, para que un envío fallido no deje vigente un enlace que nadie ha recibido (R7). Una
    /// cuenta sin registro (anterior a exigir la confirmación) no tiene enlace vigente.
    /// </summary>
    internal static class EnlaceConfirmacionVigente
    {
        private const string Proveedor = "[IrregularVerbs]";
        private const string Nombre = "ConfirmacionCorreo";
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
