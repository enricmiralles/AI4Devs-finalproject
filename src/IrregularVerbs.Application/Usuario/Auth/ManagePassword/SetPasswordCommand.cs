using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using IrregularVerbs.Application.Behaviours.LogPerformance;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePassword
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    [LogPerformanceExcludeContent]
    public sealed record SetPasswordCommand(ClaimsPrincipal User, string NewPassword) : ICommand<SetPasswordResult>;

    public sealed record SetPasswordResult(bool UserFound, bool Succeeded, IReadOnlyList<string> Errors);

    public sealed class SetPasswordHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<SetPasswordCommand, SetPasswordResult>
    {
        public async Task<SetPasswordResult> Handle(SetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new SetPasswordResult(false, false, []);
            }

            var result = await userManager.AddPasswordAsync(user, request.NewPassword);
            if (!result.Succeeded)
            {
                return new SetPasswordResult(true, false, result.Errors.Select(e => e.Description).ToArray());
            }

            await signInManager.RefreshSignInAsync(user);
            return new SetPasswordResult(true, true, []);
        }
    }
}
