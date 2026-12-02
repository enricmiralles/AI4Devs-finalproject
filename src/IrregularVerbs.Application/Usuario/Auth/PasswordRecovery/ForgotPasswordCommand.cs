using IrregularVerbs.Application.Behaviours.Authorization;
using System.Text;
using System.Text.Encodings.Web;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace IrregularVerbs.Application.Usuario.Auth.PasswordRecovery
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ForgotPasswordCommand(string Email) : ICommand;

    public sealed class ForgotPasswordHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        IEmailSender<IrregularVerbs.Domain.Usuario.Usuario> emailSender,
        NavigationManager navigationManager)
        : IRequestHandler<ForgotPasswordCommand>
    {
        public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            // Si se exige confirmar el email, solo se envía a cuentas confirmadas; si no se exige, ninguna cuenta nueva lo
            // estaría y nadie podría recuperar su contraseña. En ningún caso se revela si la cuenta existe o está confirmada.
            if (user is null
                || (userManager.Options.SignIn.RequireConfirmedAccount && !await userManager.IsEmailConfirmedAsync(user)))
            {
                return;
            }

            var code = await userManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = navigationManager.GetUriWithQueryParameters(
                navigationManager.ToAbsoluteUri("Account/ResetPassword").AbsoluteUri,
                new Dictionary<string, object?> { ["code"] = code });

            await emailSender.SendPasswordResetLinkAsync(user, request.Email, HtmlEncoder.Default.Encode(callbackUrl));
        }
    }
}
