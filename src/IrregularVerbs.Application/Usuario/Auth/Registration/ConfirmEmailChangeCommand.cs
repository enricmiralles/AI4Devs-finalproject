using IrregularVerbs.Application.Behaviours.Authorization;
using System.Text;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ConfirmEmailChangeCommand(string UserId, string Email, string Code) : ICommand<ConfirmEmailChangeResult>;

    public sealed record ConfirmEmailChangeResult(bool UserFound, bool EmailChangeSucceeded, bool UserNameChangeSucceeded);

    public sealed class ConfirmEmailChangeHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<ConfirmEmailChangeCommand, ConfirmEmailChangeResult>
    {
        public async Task<ConfirmEmailChangeResult> Handle(ConfirmEmailChangeCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByIdAsync(request.UserId);
            if (user is null)
            {
                return new ConfirmEmailChangeResult(false, false, false);
            }

            var code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Code));
            var emailResult = await userManager.ChangeEmailAsync(user, request.Email, code);
            if (!emailResult.Succeeded)
            {
                return new ConfirmEmailChangeResult(true, false, false);
            }

            // In this template, e-mail and username are one and the same.
            var userNameResult = await userManager.SetUserNameAsync(user, request.Email);
            if (!userNameResult.Succeeded)
            {
                return new ConfirmEmailChangeResult(true, true, false);
            }

            await signInManager.RefreshSignInAsync(user);
            return new ConfirmEmailChangeResult(true, true, true);
        }
    }
}
