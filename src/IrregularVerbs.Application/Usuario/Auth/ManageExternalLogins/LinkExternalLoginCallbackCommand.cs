using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageExternalLogins
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record LinkExternalLoginCallbackCommand(ClaimsPrincipal User) : ICommand<LinkExternalLoginResult>;

    public sealed record LinkExternalLoginResult(bool UserFound, bool InfoFound, bool Succeeded);

    public sealed class LinkExternalLoginCallbackHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<LinkExternalLoginCallbackCommand, LinkExternalLoginResult>
    {
        public async Task<LinkExternalLoginResult> Handle(LinkExternalLoginCallbackCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new LinkExternalLoginResult(false, false, false);
            }

            var userId = await userManager.GetUserIdAsync(user);
            var info = await signInManager.GetExternalLoginInfoAsync(userId);
            if (info is null)
            {
                return new LinkExternalLoginResult(true, false, false);
            }

            var result = await userManager.AddLoginAsync(user, info);
            if (result.Succeeded)
            {
                // Solo se cierra la cookie externa del proveedor (la de este vínculo). SignInManager.SignOutAsync cerraría
                // también la de la aplicación y la persona perdería la sesión al vincular.
                await signInManager.Context.SignOutAsync(IdentityConstants.ExternalScheme);
            }

            return new LinkExternalLoginResult(true, true, result.Succeeded);
        }
    }
}
