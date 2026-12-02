using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageTwoFactor
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GenerateRecoveryCodesCommand(ClaimsPrincipal User) : ICommand<GenerateRecoveryCodesResult>;

    public sealed record GenerateRecoveryCodesResult(bool UserFound, bool Is2faEnabled, IReadOnlyList<string>? RecoveryCodes);

    public sealed class GenerateRecoveryCodesHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<GenerateRecoveryCodesCommand, GenerateRecoveryCodesResult>
    {
        public async Task<GenerateRecoveryCodesResult> Handle(GenerateRecoveryCodesCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new GenerateRecoveryCodesResult(false, false, null);
            }

            if (!await userManager.GetTwoFactorEnabledAsync(user))
            {
                return new GenerateRecoveryCodesResult(true, false, null);
            }

            var codes = (await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10))?.ToArray() ?? [];
            return new GenerateRecoveryCodesResult(true, true, codes);
        }
    }
}
