using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace IrregularVerbs.Application.Usuario.Auth.ManageEmail
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record SendEmailVerificationCommand(ClaimsPrincipal User) : ICommand<bool>;

    public sealed class SendEmailVerificationHandler(
        UserManager<Domain.Usuario.Usuario> userManager,
        IEmailSender<Domain.Usuario.Usuario> emailSender,
        NavigationManager navigationManager)
        : IRequestHandler<SendEmailVerificationCommand, bool>
    {
        public async Task<bool> Handle(SendEmailVerificationCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return false;
            }

            var email = await userManager.GetEmailAsync(user);
            if (email is null)
            {
                return false;
            }

            var userId = await userManager.GetUserIdAsync(user);
            var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = navigationManager.GetUriWithQueryParameters(
                navigationManager.ToAbsoluteUri("Account/ConfirmEmail").AbsoluteUri,
                // Sin otra operación que retomar, "Continuar" lleva a la página de inicio (ConfirmEmail).
                new Dictionary<string, object?> { ["userId"] = userId, ["code"] = code, ["returnUrl"] = "/" });

            await emailSender.SendConfirmationLinkAsync(user, email, HtmlEncoder.Default.Encode(callbackUrl));
            return true;
        }
    }
}
