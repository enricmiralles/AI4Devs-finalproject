using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePassword
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record ChangePasswordCommand(ClaimsPrincipal User, string OldPassword, string NewPassword)
        : ICommand<ChangePasswordResult>;

    public sealed record ChangePasswordResult(bool UserFound, bool Succeeded, IReadOnlyList<string> Errors);

    public sealed class ChangePasswordHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<ChangePasswordCommand, ChangePasswordResult>
    {
        public async Task<ChangePasswordResult> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new ChangePasswordResult(false, false, []);
            }

            var result = await userManager.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return new ChangePasswordResult(true, false, result.Errors.Select(e => e.Description).ToArray());
            }

            await signInManager.RefreshSignInAsync(user);
            return new ChangePasswordResult(true, true, []);
        }
    }
}
