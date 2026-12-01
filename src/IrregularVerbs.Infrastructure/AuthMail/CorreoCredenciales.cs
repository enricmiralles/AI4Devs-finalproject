using System.Net;
using IrregularVerbs.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbs.Infrastructure.AuthMail
{
    /// <summary>
    /// Correos de credenciales del Administrador enviados con el proveedor de correo real (<see cref="IEmailClient"/>). Los
    /// textos salen del recurso Textos; el enlace al inicio de sesión se construye con la dirección de la petición en
    /// curso o, si no la hay, con Server:BaseURL.
    /// </summary>
    public sealed class CorreoCredenciales(
        IEmailClient emailClient,
        IStringLocalizer<RecursosApp> localizer,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration) : ICorreoCredenciales
    {
        public bool Disponible => true;

        public Task EnviarCuentaCreadaAsync(string email, string nombre, string password, CancellationToken cancellationToken)
        {
            return this.EnviarAsync(email, nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoCuentaCreadaAsunto), nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoCuentaCreadaCuerpo), nombre, password);
        }

        public Task EnviarPasswordRestablecidaAsync(string email, string nombre, string password, CancellationToken cancellationToken)
        {
            return this.EnviarAsync(email, nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoPasswordRestablecidaAsunto), nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoPasswordRestablecidaCuerpo), nombre, password);
        }

        private Task EnviarAsync(string email, string claveAsunto, string claveCuerpo, string nombre, string password)
        {
            string asunto;
            string cuerpo;

            // Siempre en el idioma por defecto. El ámbito solo envuelve la construcción de los textos, no el envío.
            using (CulturaCorreo.PorDefecto())
            {
                asunto = localizer[claveAsunto].Value;

                // {0} nombre, {1} usuario (email), {2} contraseña, {3} enlace al inicio de sesión. Todo codificado para HTML.
                cuerpo = localizer[claveCuerpo,
                    WebUtility.HtmlEncode(nombre),
                    WebUtility.HtmlEncode(email),
                    WebUtility.HtmlEncode(password),
                    WebUtility.HtmlEncode(this.UrlInicioSesion())].Value;
            }

            return emailClient.SendEmailAsync(email, asunto, cuerpo);
        }

        private string UrlInicioSesion()
        {
            HttpRequest? peticion = httpContextAccessor.HttpContext?.Request;
            string baseUrl = peticion is not null
                ? $"{peticion.Scheme}://{peticion.Host}{peticion.PathBase}"
                : configuration["Server:BaseURL"] ?? string.Empty;

            return $"{baseUrl.TrimEnd('/')}/Account/Login";
        }
    }

    /// <summary>Sin proveedor de correo real no se pueden enviar credenciales: la pantalla de usuarios no lo ofrece.</summary>
    public sealed class CorreoCredencialesNoDisponible : ICorreoCredenciales
    {
        public bool Disponible => false;

        public Task EnviarCuentaCreadaAsync(string email, string nombre, string password, CancellationToken cancellationToken)
            => throw new InvalidOperationException("No hay proveedor de correo real para enviar credenciales.");

        public Task EnviarPasswordRestablecidaAsync(string email, string nombre, string password, CancellationToken cancellationToken)
            => throw new InvalidOperationException("No hay proveedor de correo real para enviar credenciales.");
    }
}
