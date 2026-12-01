using IrregularVerbs.Application.Behaviours.Authorization;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Json;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePersonalData
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetPersonalDataExportQuery(ClaimsPrincipal User) : IQuery<byte[]?>;

    public sealed class GetPersonalDataExportHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, ILogger<GetPersonalDataExportHandler> logger)
        : IRequestHandler<GetPersonalDataExportQuery, byte[]?>
    {
        public async Task<byte[]?> Handle(GetPersonalDataExportQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return null;
            }

            var userId = await userManager.GetUserIdAsync(user);
            logger.LogInformation("User with ID '{UserId}' asked for their personal data.", userId);

            var personalData = new Dictionary<string, string>();
            var personalDataProps = typeof(IrregularVerbs.Domain.Usuario.Usuario).GetProperties()
                .Where(prop => Attribute.IsDefined(prop, typeof(PersonalDataAttribute)));
            foreach (var prop in personalDataProps)
            {
                personalData.Add(prop.Name, prop.GetValue(user)?.ToString() ?? "null");
            }

            var logins = await userManager.GetLoginsAsync(user);
            foreach (var login in logins)
            {
                personalData.Add($"{login.LoginProvider} external login provider key", login.ProviderKey);
            }

            var authenticatorKey = await userManager.GetAuthenticatorKeyAsync(user);
            if (authenticatorKey is not null)
            {
                personalData.Add("Authenticator Key", authenticatorKey);
            }

            return JsonSerializer.SerializeToUtf8Bytes(personalData);
        }
    }
}
