using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Configuration;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Application.Usuario.Auth.ManageExternalLogins
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record RemoveExternalLoginCommand(ClaimsPrincipal User, string LoginProvider, string ProviderKey)
        : ICommand<RemoveExternalLoginResult>;

    public sealed record RemoveExternalLoginResult(bool UserFound, bool Succeeded);

    public sealed class RemoveExternalLoginHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager,
        IOptions<AutenticacionSettings> autenticacionSettings)
        : IRequestHandler<RemoveExternalLoginCommand, RemoveExternalLoginResult>
    {
        public async Task<RemoveExternalLoginResult> Handle(RemoveExternalLoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new RemoveExternalLoginResult(false, false);
            }

            int vinculos = (await userManager.GetLoginsAsync(user)).Count;
            if (!await PuedeQuitarVinculoAsync(userManager, user, vinculos, autenticacionSettings.Value))
            {
                return new RemoveExternalLoginResult(true, false);
            }

            var result = await userManager.RemoveLoginAsync(user, request.LoginProvider, request.ProviderKey);
            if (result.Succeeded)
            {
                await signInManager.RefreshSignInAsync(user);
            }

            return new RemoveExternalLoginResult(true, result.Succeeded);
        }

        /// <summary>
        /// Un vínculo externo solo se puede quitar si a la persona le queda otra forma de entrar: otro proveedor vinculado o
        /// una contraseña que sirva, es decir, con usuarios locales activos (Autenticacion:LocalUsers).
        /// </summary>
        public static async Task<bool> PuedeQuitarVinculoAsync(
            UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
            IrregularVerbs.Domain.Usuario.Usuario user,
            int vinculos,
            AutenticacionSettings settings)
        {
            return vinculos > 1 || (settings.LocalUsers && await userManager.HasPasswordAsync(user));
        }
    }
}
