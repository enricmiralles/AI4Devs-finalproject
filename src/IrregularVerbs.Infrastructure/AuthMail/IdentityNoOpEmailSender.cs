
using IrregularVerbs.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace IrregularVerbsWeb.Infrastructure.AuthMail;

// Emisor de correo que no envía nada, para cuando no hay proveedor de correo real. Solo es válido si no se exige
// confirmar el email (Autenticacion:ConfirmarEmail:RequiereConfirmarEmail = false); si se exige, la aplicación no arranca.
public sealed class IdentityNoOpEmailSender : IEmailSender<IrregularVerbs.Domain.Usuario.Usuario>, INoOpEmailSender
{
    public Task SendConfirmationLinkAsync(IrregularVerbs.Domain.Usuario.Usuario user, string email, string confirmationLink) =>
        Task.CompletedTask;

    public Task SendPasswordResetLinkAsync(IrregularVerbs.Domain.Usuario.Usuario user, string email, string resetLink) =>
        Task.CompletedTask;

    public Task SendPasswordResetCodeAsync(IrregularVerbs.Domain.Usuario.Usuario user, string email, string resetCode) =>
        Task.CompletedTask;
}
