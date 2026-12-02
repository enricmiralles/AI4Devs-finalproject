using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Configuration;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Usuario.Auth.Login;

namespace IrregularVerbs.Application.Usuario.Auth.ManageExternalLogins
{
    public sealed record ExternalLoginEntryDto(string LoginProvider, string ProviderKey, string? ProviderDisplayName);

    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetExternalLoginsQuery(ClaimsPrincipal User) : IQuery<ExternalLoginsDto?>;

    public sealed record ExternalLoginsDto(
        IReadOnlyList<ExternalLoginEntryDto> CurrentLogins,
        IReadOnlyList<string> OtherLogins,
        bool ShowRemoveButton);

    public sealed class GetExternalLoginsHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        IConfiguration configuration,
        IOptions<AutenticacionSettings> autenticacionSettings)
        : IRequestHandler<GetExternalLoginsQuery, ExternalLoginsDto?>
    {
        public async Task<ExternalLoginsDto?> Handle(GetExternalLoginsQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return null;
            }

            var currentLogins = await userManager.GetLoginsAsync(user);
            var otherLogins = ProveedoresLoginExterno.Configurados(configuration)
                .Where(proveedor => currentLogins.All(login => proveedor != login.LoginProvider))
                .ToArray();

            var showRemoveButton = await RemoveExternalLoginHandler.PuedeQuitarVinculoAsync(
                userManager, user, currentLogins.Count, autenticacionSettings.Value);

            return new ExternalLoginsDto(
                currentLogins.Select(l => new ExternalLoginEntryDto(l.LoginProvider, l.ProviderKey, l.ProviderDisplayName)).ToArray(),
                otherLogins,
                showRemoveButton);
        }
    }
}
