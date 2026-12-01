using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageTwoFactor
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetTwoFactorStatusQuery(ClaimsPrincipal User) : IQuery<TwoFactorStatusDto?>;

    public sealed record TwoFactorStatusDto(bool HasAuthenticator, int RecoveryCodesLeft, bool Is2faEnabled, bool IsMachineRemembered);

    public sealed class GetTwoFactorStatusHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto?>
    {
        public async Task<TwoFactorStatusDto?> Handle(GetTwoFactorStatusQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return null;
            }

            var hasAuthenticator = await userManager.GetAuthenticatorKeyAsync(user) is not null;
            var is2faEnabled = await userManager.GetTwoFactorEnabledAsync(user);
            var isMachineRemembered = await signInManager.IsTwoFactorClientRememberedAsync(user);
            var recoveryCodesLeft = await userManager.CountRecoveryCodesAsync(user);

            return new TwoFactorStatusDto(hasAuthenticator, recoveryCodesLeft, is2faEnabled, isMachineRemembered);
        }
    }
}
