using System.Collections.Concurrent;
using System.Net;
using IrregularVerbs.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>Correo de cuenta capturado por <see cref="CorreoDePrueba"/>.</summary>
    public sealed record CorreoEnviado(string Para, string Tipo, string Contenido);

    /// <summary>
    /// Emisor de correos de cuenta de los tests: no envía nada, guarda cada correo para que el test pueda abrir su enlace.
    /// Sustituye al emisor real, así que la app arranca exigiendo la confirmación del email (configuración coherente).
    /// </summary>
    public sealed class CorreoDePrueba : IEmailSender<UsuarioDominio>, ICorreoCredenciales
    {
        public const string Confirmacion = "Confirmacion";
        public const string Restablecimiento = "Restablecimiento";
        public const string CuentaCreada = "CuentaCreada";
        public const string PasswordRestablecida = "PasswordRestablecida";

        public bool Disponible => true;

        /// <summary>Última contraseña enviada a ese email por el Administrador (alta o restablecimiento).</summary>
        public string UltimaPasswordEnviada(string email) =>
            this.EnviadosA(email).Last(c => c.Tipo is CuentaCreada or PasswordRestablecida).Contenido;

        private readonly ConcurrentDictionary<string, bool> fallos = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Hace que cualquier envío a ese destinatario falle, como un servidor de correo caído (solo a él).</summary>
        public void FallarEnviosA(string email) => this.fallos[email] = true;

        private void ComprobarFallo(string email)
        {
            if (this.fallos.ContainsKey(email))
            {
                throw new InvalidOperationException($"Fallo simulado al enviar el correo a {email}.");
            }
        }

        public Task EnviarCuentaCreadaAsync(string email, string nombre, string password, CancellationToken cancellationToken)
        {
            this.ComprobarFallo(email);
            this.enviados.Enqueue(new CorreoEnviado(email, CuentaCreada, password));
            return Task.CompletedTask;
        }

        public Task EnviarPasswordRestablecidaAsync(string email, string nombre, string password, CancellationToken cancellationToken)
        {
            this.ComprobarFallo(email);
            this.enviados.Enqueue(new CorreoEnviado(email, PasswordRestablecida, password));
            return Task.CompletedTask;
        }

        private readonly ConcurrentQueue<CorreoEnviado> enviados = new();

        public IReadOnlyList<CorreoEnviado> EnviadosA(string email) =>
            this.enviados.Where(c => string.Equals(c.Para, email, StringComparison.OrdinalIgnoreCase)).ToList();

        /// <summary>Último enlace de confirmación enviado a ese email, ya decodificado (relativo a la app).</summary>
        public string UltimoEnlaceDeConfirmacion(string email)
        {
            CorreoEnviado correo = this.EnviadosA(email).Last(c => c.Tipo == Confirmacion);

            return new Uri(WebUtility.HtmlDecode(correo.Contenido)).PathAndQuery;
        }

        public Task SendConfirmationLinkAsync(UsuarioDominio user, string email, string confirmationLink)
        {
            this.ComprobarFallo(email);
            this.enviados.Enqueue(new CorreoEnviado(email, Confirmacion, confirmationLink));
            return Task.CompletedTask;
        }

        public Task SendPasswordResetLinkAsync(UsuarioDominio user, string email, string resetLink)
        {
            this.enviados.Enqueue(new CorreoEnviado(email, Restablecimiento, resetLink));
            return Task.CompletedTask;
        }

        public Task SendPasswordResetCodeAsync(UsuarioDominio user, string email, string resetCode)
        {
            this.enviados.Enqueue(new CorreoEnviado(email, Restablecimiento, resetCode));
            return Task.CompletedTask;
        }
    }
}
