using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageExternalLogins
{
    // Challenge construction for the "sign in with an external provider" hand-off.
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record BuildExternalLoginChallengePropertiesQuery(string Provider, string RedirectUrl, string? UserId)
        : IQuery<AuthenticationProperties>;

    public sealed class BuildExternalLoginChallengePropertiesHandler(SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<BuildExternalLoginChallengePropertiesQuery, AuthenticationProperties>
    {
        public Task<AuthenticationProperties> Handle(BuildExternalLoginChallengePropertiesQuery request, CancellationToken cancellationToken)
            => Task.FromResult(signInManager.ConfigureExternalAuthenticationProperties(request.Provider, request.RedirectUrl, request.UserId));
    }
}
