using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;

namespace IrregularVerbs.Infrastructure.Mail
{
    /// <summary>
    /// Envía correo por SMTP (MailKit) con la configuración de la sección <c>Smtp</c> (<see cref="SmtpSettings"/>). Abre una
    /// conexión por correo: el volumen de la aplicación (correos de cuenta) no justifica mantenerla abierta.
    /// </summary>
    public class SmtpEmailSender : IEmailClient
    {
        private const string ErrorEnvio = "Error al enviar el email por SMTP";

        private readonly SmtpSettings options;
        private readonly ILogger<SmtpEmailSender> logger;

        public SmtpEmailSender(IOptions<SmtpSettings> options, ILogger<SmtpEmailSender> logger)
        {
            this.options = options.Value;
            this.logger = logger;
        }

        /// <summary>
        /// Convierte <see cref="SmtpSettings.Seguridad"/> en la opción de MailKit. Lanza <see cref="InvalidOperationException"/>
        /// si el valor no es válido (lo usa también la comprobación de arranque de <c>Program.cs</c>).
        /// </summary>
        public static SecureSocketOptions OpcionSeguridad(string? seguridad)
        {
            if (string.IsNullOrWhiteSpace(seguridad))
            {
                return SecureSocketOptions.StartTls;
            }

            if (Enum.TryParse<SecureSocketOptions>(seguridad, ignoreCase: true, out var opcion) && Enum.IsDefined(opcion))
            {
                return opcion;
            }

            throw new InvalidOperationException(
                $"Valor no válido en Smtp:Seguridad ('{seguridad}'). Valores admitidos: {string.Join(", ", Enum.GetNames<SecureSocketOptions>())}");
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Mismas validaciones que MsGraphEmailSender: sin destinatario, asunto o cuerpo no se envía nada.
            if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(htmlMessage) || string.IsNullOrEmpty(email))
            {
                return;
            }

            var mensaje = this.CrearMensaje(email, subject, htmlMessage);

            using var cliente = this.CrearCliente();
            cliente.Timeout = (int)TimeSpan.FromSeconds(this.options.TimeoutSegundos).TotalMilliseconds;

            try
            {
                await cliente.ConnectAsync(this.options.Host, this.options.Port, OpcionSeguridad(this.options.Seguridad));

                if (this.options.RequiereAutenticacion)
                {
                    await cliente.AuthenticateAsync(this.options.Usuario, this.options.Password);
                }

                await cliente.SendAsync(new SendRequest(mensaje));
                await cliente.DisconnectAsync(quit: true);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "{Mensaje}. Servidor: {Host}:{Puerto}", ErrorEnvio, this.options.Host, this.options.Port);
                throw;
            }
        }

        /// <summary>Crea el cliente SMTP. Los tests lo sustituyen para no conectar con un servidor real.</summary>
        protected virtual ISmtpClient CrearCliente() => new SmtpClient();

        private MimeMessage CrearMensaje(string email, string subject, string htmlMessage)
        {
            var mensaje = new MimeMessage();
            mensaje.From.Add(new MailboxAddress(this.options.NombreFrom ?? string.Empty, this.options.EmailFrom));
            mensaje.To.Add(MailboxAddress.Parse(email));
            mensaje.Subject = subject;
            mensaje.Body = new BodyBuilder { HtmlBody = htmlMessage }.ToMessageBody();
            return mensaje;
        }
    }
}
