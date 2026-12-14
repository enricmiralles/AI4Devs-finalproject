using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using IrregularVerbs.Application.Usuario;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;
using ValidadorEmail = IrregularVerbs.Domain.Usuario.ValidadorEmail;

namespace IrregularVerbs.Application.AdministracionUsuarios
{
    /// <summary>
    /// Reglas del correo de una cuenta que comparten el alta y la edición del Administrador: normalización, formato,
    /// unicidad y envío del correo de confirmación. El correo es también el nombre de usuario.
    /// </summary>
    internal static class CorreoCuenta
    {
        /// <summary>El correo se compara y se guarda sin espacios al principio ni al final y en minúsculas (E01-HU06 RN7).</summary>
        public static string Normalizar(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

        /// <summary>Formato y caracteres del correo (que es el nombre de usuario, sin acentos ni otros caracteres especiales).</summary>
        public static void Validar(string email)
        {
            if (!ValidadorEmail.EsValido(email))
            {
                throw new ValidationException("UsuarioEmailInvalido", string.Empty, null);
            }

            if (!IrregularVerbs.Shared.NombreUsuario.CaracteresValidos(email))
            {
                throw new ValidationException("UsuarioEmailConAcentos", string.Empty, null);
            }
        }

        /// <summary>Que ninguna otra cuenta (excluyendo <paramref name="idExcluido"/>, si se indica) tenga ya el correo, también inactiva.</summary>
        public static async Task ComprobarLibreAsync(UserManager<UsuarioDominio> userManager, string email, int? idExcluido = null)
        {
            UsuarioDominio? porCorreo = await userManager.FindByEmailAsync(email);
            UsuarioDominio? porNombre = await userManager.FindByNameAsync(email);

            if ((porCorreo != null && porCorreo.Id != idExcluido) || (porNombre != null && porNombre.Id != idExcluido))
            {
                throw new ValidationException("UsuarioEmailEnUso", string.Empty, null);
            }
        }

        /// <summary>
        /// Un fallo al enviar un correo se registra y llega a la persona como un error entendible; sin detalle técnico. La clave
        /// por defecto es la del alta de cuentas; otra acción pasa la suya.
        /// </summary>
        public static async Task EnviarAsync(ILogger logger, string email, Func<Task> envio, string claveError = "UsuarioCorreoNoEnviado")
        {
            try
            {
                await envio();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "No se pudo enviar el correo de la cuenta {Email}", email);
                throw new ValidationException(claveError, string.Empty, null);
            }
        }

        /// <summary>
        /// Envía el correo de confirmación con un enlace nuevo, construido con la dirección pública, y registra que hay un enlace
        /// vigente (E01-HU17).
        /// </summary>
        public static async Task EnviarConfirmacionAsync(
            UserManager<UsuarioDominio> userManager,
            IEmailSender<UsuarioDominio> emailSender,
            IDireccionPublica direccionPublica,
            ILogger logger,
            TimeProvider timeProvider,
            UsuarioDominio cuenta,
            string email)
        {
            string enlace = await EnlaceConfirmacionCorreo.ConstruirAsync(userManager, direccionPublica, cuenta);
            await EnviarAsync(logger, email, () => emailSender.SendConfirmationLinkAsync(
                cuenta, email, System.Text.Encodings.Web.HtmlEncoder.Default.Encode(enlace)));

            // Después de enviar: si el envío falla no queda como vigente un enlace que nadie ha recibido (E01-HU17 R7).
            await EnlaceConfirmacionVigente.RegistrarAsync(userManager, cuenta, timeProvider.GetUtcNow());
        }
    }
}
