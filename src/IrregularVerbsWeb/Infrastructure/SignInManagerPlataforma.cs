using IrregularVerbs.Domain.Usuario;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace IrregularVerbsWeb.InfrastructureWeb;

/// <summary>
/// <see cref="SignInManager{TUser}"/> que no deja entrar a una cuenta inactiva (<see cref="Usuario.Activa"/>) por ningún
/// camino: ni con contraseña, ni con una sesión «recordarme» que se revalida, ni con un refresh token
/// (<c>AuthorizationController.Exchange</c> usa <see cref="CanSignInAsync"/>). Ver "Cuenta inactiva" en
/// <c>docs/dev-standards/autenticacion.md</c>.
/// </summary>
public class SignInManagerPlataforma(
    UserManager<Usuario> userManager,
    IHttpContextAccessor contextAccessor,
    IUserClaimsPrincipalFactory<Usuario> claimsFactory,
    IOptions<IdentityOptions> optionsAccessor,
    ILogger<SignInManager<Usuario>> logger,
    IAuthenticationSchemeProvider schemes,
    IUserConfirmation<Usuario> confirmation)
    : SignInManager<Usuario>(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes, confirmation)
{
    public override async Task<bool> CanSignInAsync(Usuario user)
        => user.Activa && await base.CanSignInAsync(user);

    /// <summary>Lo usa la revalidación de la cookie: una cuenta desactivada con la sesión abierta la pierde en la siguiente.</summary>
    public override async Task<bool> ValidateSecurityStampAsync(Usuario? user, string? securityStamp)
        => user is { Activa: true } && await base.ValidateSecurityStampAsync(user, securityStamp);
}
