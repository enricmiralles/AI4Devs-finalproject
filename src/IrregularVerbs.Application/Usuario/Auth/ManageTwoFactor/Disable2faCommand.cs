using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageTwoFactor
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record Disable2faCommand(ClaimsPrincipal User) : ICommand<Disable2faResult>;

    public sealed record Disable2faResult(bool UserFound, bool Succeeded);

    public sealed class Disable2faHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<Disable2faCommand, Disable2faResult>
    {
        public async Task<Disable2faResult> Handle(Disable2faCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new Disable2faResult(false, false);
            }

            var result = await userManager.SetTwoFactorEnabledAsync(user, false);
            return new Disable2faResult(true, result.Succeeded);
        }
    }
}
