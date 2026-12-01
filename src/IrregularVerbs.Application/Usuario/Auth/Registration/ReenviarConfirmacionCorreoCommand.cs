using IrregularVerbs.Application.Behaviours.Authorization;
using System.Text;
using System.Text.Encodings.Web;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    /// <summary>
    /// Reenvía el enlace de confirmación a la cuenta que identifica el token de la página "Confirma tu correo electrónico".
    /// Devuelve false si el token no es válido o ha caducado. Si la cuenta ya está confirmada no envía nada.
    /// </summary>
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ReenviarConfirmacionCorreoCommand(string? Token) : ICommand<bool>;

    public sealed class ReenviarConfirmacionCorreoHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        IEmailSender<IrregularVerbs.Domain.Usuario.Usuario> emailSender,
        NavigationManager navigationManager,
        TokenCorreoSinConfirmar tokenCorreoSinConfirmar)
        : IRequestHandler<ReenviarConfirmacionCorreoCommand, bool>
    {
        public async Task<bool> Handle(ReenviarConfirmacionCorreoCommand request, CancellationToken cancellationToken)
        {
            string? userId = tokenCorreoSinConfirmar.Leer(request.Token);
            var user = userId is null ? null : await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return false;
            }

            string? email = await userManager.GetEmailAsync(user);

            if (email is null || await userManager.IsEmailConfirmedAsync(user))
            {
                return true;
            }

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
