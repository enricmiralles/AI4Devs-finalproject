using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageTwoFactor
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record VerifyAuthenticatorCommand(ClaimsPrincipal User, string Code) : ICommand<VerifyAuthenticatorResult>;

    public sealed record VerifyAuthenticatorResult(bool UserFound, bool Succeeded, IReadOnlyList<string>? RecoveryCodes);

    public sealed class VerifyAuthenticatorHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<VerifyAuthenticatorCommand, VerifyAuthenticatorResult>
    {
        public async Task<VerifyAuthenticatorResult> Handle(VerifyAuthenticatorCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new VerifyAuthenticatorResult(false, false, null);
            }

            var verificationCode = request.Code.Replace(" ", string.Empty).Replace("-", string.Empty);
            var isValid = await userManager.VerifyTwoFactorTokenAsync(user, userManager.Options.Tokens.AuthenticatorTokenProvider, verificationCode);
            if (!isValid)
            {
                return new VerifyAuthenticatorResult(true, false, null);
            }

            await userManager.SetTwoFactorEnabledAsync(user, true);

            IReadOnlyList<string>? recoveryCodes = null;
            if (await userManager.CountRecoveryCodesAsync(user) == 0)
            {
                recoveryCodes = (await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10))?.ToArray() ?? [];
            }

            return new VerifyAuthenticatorResult(true, true, recoveryCodes);
        }
    }
}
