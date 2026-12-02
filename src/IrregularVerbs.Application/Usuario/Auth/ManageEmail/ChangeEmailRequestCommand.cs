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
    public sealed record ChangeEmailRequestCommand(ClaimsPrincipal User, string NewEmail) : ICommand<ChangeEmailRequestResult>;

    /// <param name="EmailInUse">El email nuevo ya pertenece a otra cuenta (sin distinguir mayúsculas): no se envía ningún enlace.</param>
    public sealed record ChangeEmailRequestResult(bool UserFound, bool Unchanged, bool EmailInUse = false);

    public sealed class ChangeEmailRequestHandler(
        UserManager<Domain.Usuario.Usuario> userManager,
        IEmailSender<Domain.Usuario.Usuario> emailSender,
        NavigationManager navigationManager)
        : IRequestHandler<ChangeEmailRequestCommand, ChangeEmailRequestResult>
    {
        public async Task<ChangeEmailRequestResult> Handle(ChangeEmailRequestCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new ChangeEmailRequestResult(false, false);
            }

            var currentEmail = await userManager.GetEmailAsync(user);
            if (request.NewEmail == currentEmail)
            {
                return new ChangeEmailRequestResult(true, true);
            }

            // La unicidad se comprueba ya al solicitar el cambio, no solo al confirmarlo: así no se envía un enlace que
            // luego no se podría usar. FindByEmailAsync normaliza igual que Identity, sin distinguir mayúsculas.
            var owner = await userManager.FindByEmailAsync(request.NewEmail);
            if (owner is not null && owner.Id != user.Id)
            {
                return new ChangeEmailRequestResult(true, false, EmailInUse: true);
            }

            var userId = await userManager.GetUserIdAsync(user);
            var code = await userManager.GenerateChangeEmailTokenAsync(user, request.NewEmail);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = navigationManager.GetUriWithQueryParameters(
                navigationManager.ToAbsoluteUri("Account/ConfirmEmailChange").AbsoluteUri,
                new Dictionary<string, object?> { ["userId"] = userId, ["email"] = request.NewEmail, ["code"] = code });

            await emailSender.SendConfirmationLinkAsync(user, request.NewEmail, HtmlEncoder.Default.Encode(callbackUrl));

            return new ChangeEmailRequestResult(true, false);
        }
    }
}
