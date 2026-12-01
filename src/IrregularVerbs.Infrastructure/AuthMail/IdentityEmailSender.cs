using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Domain.Usuario;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbs.Infrastructure.AuthMail
{
    public class IdentityEmailSender : IEmailSender<IrregularVerbs.Domain.Usuario.Usuario>
    {

        private readonly IEmailClient emailSender;
        private readonly IStringLocalizer<RecursosApp> localizer;

        public IdentityEmailSender(IEmailClient emailSender, IStringLocalizer<RecursosApp> localizer)
        {
            this.emailSender = emailSender;
            this.localizer = localizer;
        }

        // Los enlaces ya llegan codificados para HTML desde los handlers.
        public Task SendConfirmationLinkAsync(IrregularVerbs.Domain.Usuario.Usuario user, string email, string confirmationLink) =>
            EnviarAsync(email, nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoConfirmarEmailAsunto), nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoConfirmarEmailCuerpo), confirmationLink);

        public Task SendPasswordResetLinkAsync(IrregularVerbs.Domain.Usuario.Usuario user, string email, string resetLink) =>
            EnviarAsync(email, nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerEnlaceAsunto), nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerEnlaceCuerpo), resetLink);

        public Task SendPasswordResetCodeAsync(IrregularVerbs.Domain.Usuario.Usuario user, string email, string resetCode) =>
            EnviarAsync(email, nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerCodigoAsunto), nameof(IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerCodigoCuerpo), resetCode);

        private Task EnviarAsync(string email, string claveAsunto, string claveCuerpo, string valor)
        {
            string asunto;
            string cuerpo;

            // Siempre en el idioma por defecto. El ámbito solo envuelve la construcción de los textos, no el envío.
            using (CulturaCorreo.PorDefecto())
            {
                asunto = localizer[claveAsunto].Value;
                cuerpo = localizer[claveCuerpo, valor].Value;
            }

            return emailSender.SendEmailAsync(email, asunto, cuerpo);
        }
    }
}
