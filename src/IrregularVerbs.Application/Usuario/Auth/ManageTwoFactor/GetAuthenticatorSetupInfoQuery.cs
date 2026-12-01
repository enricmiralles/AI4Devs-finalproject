using IrregularVerbs.Application.Behaviours.Authorization;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageTwoFactor
{
    // Authenticator app setup.
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetAuthenticatorSetupInfoQuery(ClaimsPrincipal User) : IQuery<AuthenticatorSetupDto?>;

    public sealed record AuthenticatorSetupDto(string SharedKey, string AuthenticatorUri);

    public sealed class GetAuthenticatorSetupInfoHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, UrlEncoder urlEncoder)
        : IRequestHandler<GetAuthenticatorSetupInfoQuery, AuthenticatorSetupDto?>
    {
        private const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";

        public async Task<AuthenticatorSetupDto?> Handle(GetAuthenticatorSetupInfoQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return null;
            }

            var unformattedKey = await userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(unformattedKey))
            {
                await userManager.ResetAuthenticatorKeyAsync(user);
                unformattedKey = await userManager.GetAuthenticatorKeyAsync(user);
            }

            var sharedKey = FormatKey(unformattedKey!);
            var email = await userManager.GetEmailAsync(user);
            var authenticatorUri = string.Format(
                CultureInfo.InvariantCulture,
                AuthenticatorUriFormat,
                urlEncoder.Encode("IrregularVerbsWeb"),
                urlEncoder.Encode(email!),
                unformattedKey);

            return new AuthenticatorSetupDto(sharedKey, authenticatorUri);
        }

        private static string FormatKey(string unformattedKey)
        {
            var result = new StringBuilder();
            var currentPosition = 0;
            while (currentPosition + 4 < unformattedKey.Length)
            {
                result.Append(unformattedKey.AsSpan(currentPosition, 4)).Append(' ');
                currentPosition += 4;
            }
            if (currentPosition < unformattedKey.Length)
            {
                result.Append(unformattedKey.AsSpan(currentPosition));
            }

            return result.ToString().ToLowerInvariant();
        }
    }
}
