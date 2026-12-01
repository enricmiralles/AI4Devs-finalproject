using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore; // OpenIddictServerAspNetCoreHelpers.GetOpenIddictServerRequest lives here
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using IrregularVerbs.Application.Usuario.Auth.Consentimiento;
using IrregularVerbsWeb.InfrastructureWeb;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace IrregularVerbsWeb.Controllers;

// Implements the OpenIddict authorization ("/connect/authorize"), token ("/connect/token") and
// userinfo ("/connect/userinfo") endpoints. This is protocol/infrastructure glue that plugs
// directly into OpenIddict's ASP.NET Core integration (the same shape as every official
// OpenIddict sample) and is therefore, unlike the app's own /api controllers
// and all Identity Blazor pages, allowed to use SignInManager/UserManager directly.
//
// Consentimiento: los clientes con ConsentType.Implicit (irregularverbs, irregularverbs-wasm) no muestran ninguna pantalla. Los de
// ConsentType.Explicit o Systematic (clientes dados de alta así) pasan la primera vez por la página de
// consentimiento /Account/Consentimiento, y la decisión aceptada se guarda como autorización permanente de OpenIddict (persona + cliente + scopes):
// no se vuelve a preguntar mientras no se pidan scopes nuevos.
public class AuthorizationController(
    IOpenIddictApplicationManager applicationManager,
    IOpenIddictAuthorizationManager authorizationManager,
    IOpenIddictScopeManager scopeManager,
    IAntiforgery antiforgery,
    TokenConsentimientoOAuth tokenConsentimiento,
    SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager,
    UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
    ClaimsUsuario claimsUsuario) : Controller
{
    [HttpGet("~/connect/authorize")]
    [HttpPost("~/connect/authorize")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Authorize()
    {
        var request = HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        var result = await HttpContext.AuthenticateAsync(IdentityConstants.ApplicationScheme);
        if (result is not { Succeeded: true })
        {
            if (request.HasPromptValue(PromptValues.None))
            {
                return Forbid(
                    authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    properties: new AuthenticationProperties(new Dictionary<string, string?>
                    {
                        [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.LoginRequired,
                        [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The user is not logged in.",
                    }));
            }

            return Challenge(
                authenticationSchemes: IdentityConstants.ApplicationScheme,
                properties: new AuthenticationProperties
                {
                    RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
                        Request.HasFormContentType ? Request.Form : Request.Query),
                });
        }

        var user = await userManager.GetUserAsync(result.Principal)
            ?? throw new InvalidOperationException("The user details cannot be retrieved.");

        var application = await applicationManager.FindByClientIdAsync(request.ClientId!)
            ?? throw new InvalidOperationException("Details concerning the calling client application cannot be found.");

        string? tipoConsentimiento = await applicationManager.GetConsentTypeAsync(application);
        if (tipoConsentimiento is not (ConsentTypes.Explicit or ConsentTypes.Systematic))
        {
            // Consentimiento implícito: la autorización se concede en cuanto la persona ha iniciado sesión.
            return await IniciarSesionAsync(user, request, autorizacionPermanente: null);
        }

        string subject = await userManager.GetUserIdAsync(user);
        string idAplicacion = (await applicationManager.GetIdAsync(application))!;
        var autorizaciones = await authorizationManager.FindAsync(
            subject: subject,
            client: idAplicacion,
            status: Statuses.Valid,
            type: AuthorizationTypes.Permanent,
            scopes: request.GetScopes()).ToListAsync();

        // Respuesta de la página de consentimiento: misma petición de autorización más la decisión.
        string? decision = Request.HasFormContentType ? Request.Form[TokenConsentimientoOAuth.CampoDecision].ToString() : null;
        if (!string.IsNullOrEmpty(decision))
        {
            // El endpoint ignora el antiforgery global (OpenIddict recibe POST de otros orígenes), así que se comprueba aquí:
            // sin él, otra web podría enviar la decisión en nombre de la persona.
            if (!await antiforgery.IsRequestValidAsync(HttpContext))
            {
                return new ContentResult { StatusCode = StatusCodes.Status400BadRequest, Content = "Invalid antiforgery token.", ContentType = "text/plain" };
            }

            if (decision != TokenConsentimientoOAuth.ValorPermitir)
            {
                return Forbid(
                    authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    properties: new AuthenticationProperties(new Dictionary<string, string?>
                    {
                        [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.AccessDenied,
                        [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The user denied the authorization request.",
                    }));
            }

            return await IniciarSesionAsync(user, request, autorizaciones.LastOrDefault(), subject, idAplicacion);
        }

        // Ya lo concedió antes con estos scopes (Systematic pregunta siempre; prompt=consent fuerza la pregunta).
        if (tipoConsentimiento == ConsentTypes.Explicit && autorizaciones.Count > 0 && !request.HasPromptValue(PromptValues.Consent))
        {
            return await IniciarSesionAsync(user, request, autorizaciones[^1], subject, idAplicacion);
        }

        if (request.HasPromptValue(PromptValues.None))
        {
            return Forbid(
                authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                properties: new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.ConsentRequired,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "Interactive user consent is required.",
                }));
        }

        return await PaginaConsentimientoAsync(request, application, user);
    }

    /// <summary>
    /// Emite el código de autorización. Con <paramref name="subject"/> e <paramref name="idAplicacion"/> (consentimiento
    /// explícito), lo asocia a la autorización permanente existente o crea una nueva, que es lo que recuerda el
    /// consentimiento; sin ellos (consentimiento implícito), OpenIddict crea una autorización ad hoc.
    /// </summary>
    private async Task<IActionResult> IniciarSesionAsync(
        IrregularVerbs.Domain.Usuario.Usuario user, OpenIddictRequest request, object? autorizacionPermanente,
        string? subject = null, string? idAplicacion = null)
    {
        var identity = await ConstruirIdentidadAsync(user, HttpContext.RequestAborted);

        identity.SetScopes(request.GetScopes());
        identity.SetResources(await scopeManager.ListResourcesAsync(identity.GetScopes()).ToListAsync());

        if (subject is not null && idAplicacion is not null)
        {
            autorizacionPermanente ??= await authorizationManager.CreateAsync(
                identity: identity,
                subject: subject,
                client: idAplicacion,
                type: AuthorizationTypes.Permanent,
                scopes: identity.GetScopes());

            identity.SetAuthorizationId(await authorizationManager.GetIdAsync(autorizacionPermanente));
        }

        identity.SetDestinations(GetDestinations);

        return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    /// <summary>
    /// Lleva a la página de consentimiento (<c>/Account/Consentimiento</c>, con el aspecto de las demás páginas de cuenta)
    /// con un token cifrado (<see cref="TokenConsentimientoOAuth"/>): el nombre del cliente, la cuenta, los scopes y los
    /// parámetros de la petición de autorización, que la página repite en campos ocultos para que la decisión vuelva aquí.
    /// </summary>
    private async Task<IActionResult> PaginaConsentimientoAsync(OpenIddictRequest request, object application, IrregularVerbs.Domain.Usuario.Usuario user)
    {
        var campos = new List<KeyValuePair<string, string>>();
        foreach (var (nombre, valor) in request.GetParameters())
        {
            // La decisión y el token antifalsificación los pone la página.
            if (nombre == TokenConsentimientoOAuth.CampoDecision || nombre.StartsWith("__RequestVerificationToken", StringComparison.Ordinal))
            {
                continue;
            }

            // En una petición de autorización cada parámetro es una cadena, o varias si se repite (p. ej. resource).
            foreach (string? elemento in (Microsoft.Extensions.Primitives.StringValues)valor)
            {
                if (elemento is not null)
                {
                    campos.Add(new(nombre, elemento));
                }
            }
        }

        var datos = new DatosConsentimientoOAuth(
            NombreCliente: await applicationManager.GetLocalizedDisplayNameAsync(application) ?? request.ClientId!,
            Cuenta: (await userManager.GetUserNameAsync(user))!,
            Scopes: [.. request.GetScopes()],
            Campos: campos);

        return LocalRedirect($"~/{Components.Account.Pages.Consentimiento.Ruta}?t={Uri.EscapeDataString(tokenConsentimiento.Emitir(datos))}");
    }

    [HttpPost("~/connect/token"), IgnoreAntiforgeryToken, Produces("application/json")]
    public async Task<IActionResult> Exchange()
    {
        var request = HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        if (request.IsAuthorizationCodeGrantType() || request.IsRefreshTokenGrantType())
        {
            var result = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

            // El código o el refresh token deja de valer si la cuenta ya no puede iniciar sesión, está bloqueada (por el
            // Administrador o por intentos fallidos) o ha cambiado su sello de seguridad desde que se emitió (bloqueo,
            // cambio de contraseña exigido o restablecido, 2FA...): la persona tiene que volver a iniciar sesión.
            var user = await userManager.FindByIdAsync(result.Principal!.GetClaim(Claims.Subject)!);
            if (user is null
                || !await signInManager.CanSignInAsync(user)
                || await userManager.IsLockedOutAsync(user)
                || !await SelloVigenteAsync(user, result.Principal!))
            {
                return Forbid(
                    authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    properties: new AuthenticationProperties(new Dictionary<string, string?>
                    {
                        [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
                        [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                            "The token is no longer valid.",
                    }));
            }

            // La identidad se reconstruye desde cero (identidad, roles y datos de la persona actuales): del principal
            // anterior solo se conservan los claims privados de OpenIddict (scopes, recursos, autorización), para que
            // un dato que ya no esté en la cuenta ni lo emita un proveedor desaparezca del token renovado.
            var identity = await ConstruirIdentidadAsync(user, HttpContext.RequestAborted);

            identity.AddClaims(result.Principal!.Claims.Where(c => c.Type.StartsWith("oi_", StringComparison.OrdinalIgnoreCase)));

            identity.SetDestinations(GetDestinations);

            return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        if (request.IsClientCredentialsGrantType())
        {
            // The client_id/client_secret pair was already validated by OpenIddict; this action
            // is only invoked when the credentials for "service-client" checked out.
            var application = await applicationManager.FindByClientIdAsync(request.ClientId!)
                ?? throw new InvalidOperationException("The calling client application cannot be found.");

            var identity = new ClaimsIdentity(
                authenticationType: TokenValidationParameters.DefaultAuthenticationType,
                nameType: Claims.Name,
                roleType: Claims.Role);

            identity.SetClaim(Claims.Subject, await applicationManager.GetClientIdAsync(application));
            identity.SetClaim(Claims.Name, await applicationManager.GetDisplayNameAsync(application));

            identity.SetScopes(request.GetScopes());
            identity.SetResources(await scopeManager.ListResourcesAsync(identity.GetScopes()).ToListAsync());
            identity.SetDestinations(GetDestinations);

            return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        throw new InvalidOperationException("The specified grant type is not supported.");
    }

    // El token lo valida el propio servidor de OpenIddict y no el esquema "Bearer": su principal trae los scopes en el
    // claim privado oi_scp (el que lee HasScope) y la cuenta en sub. El de "Bearer" no tiene oi_scp y, con
    // MapInboundClaims = false, tampoco el NameIdentifier que espera UserManager.GetUserAsync.
    [HttpGet("~/connect/userinfo"), HttpPost("~/connect/userinfo"), Produces("application/json")]
    [Authorize(AuthenticationSchemes = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Userinfo()
    {
        // OpenID Connect Core 5.3: userinfo solo admite access tokens de una petición OpenID Connect (scope openid).
        if (!User.HasScope(Scopes.OpenId))
        {
            return Forbid(
                authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                properties: new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InsufficientScope,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The 'openid' scope is required to access the userinfo endpoint.",
                }));
        }

        // En un token de client_credentials, sub es el client_id de la aplicación (no es un id de cuenta, que es int): no
        // hay persona de la que dar datos.
        string? idUsuario = User.GetClaim(Claims.Subject);
        var user = int.TryParse(idUsuario, out _) ? await userManager.FindByIdAsync(idUsuario!) : null;
        if (user is null)
        {
            return Challenge(
                authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                properties: new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidToken,
                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The specified access token is bound to an account that no longer exists.",
                }));
        }

        var claims = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            [Claims.Subject] = await userManager.GetUserIdAsync(user),
        };

        if (User.HasScope(Scopes.Email))
        {
            claims[Claims.Email] = (await userManager.GetEmailAsync(user))!;
            claims[Claims.EmailVerified] = await userManager.IsEmailConfirmedAsync(user);
        }

        if (User.HasScope(Scopes.Profile))
        {
            claims[Claims.PreferredUsername] = (await userManager.GetUserNameAsync(user))!;
        }

        if (User.HasScope(Scopes.Roles))
        {
            claims[Claims.Role] = await userManager.GetRolesAsync(user);
        }

        return Ok(claims);
    }

    [HttpGet("~/connect/logout")]
    [HttpPost("~/connect/logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();

        return SignOut(
            authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
            properties: new AuthenticationProperties { RedirectUri = "/" });
    }

    /// <summary>
    /// Claims de identidad, roles y datos de la persona (guardados en la cuenta y calculados por los proveedores) de la
    /// cuenta. No se usa en <c>client_credentials</c>: no hay persona.
    /// </summary>
    private async Task<ClaimsIdentity> ConstruirIdentidadAsync(IrregularVerbs.Domain.Usuario.Usuario user, CancellationToken cancellationToken)
    {
        var identity = new ClaimsIdentity(
            authenticationType: TokenValidationParameters.DefaultAuthenticationType,
            nameType: Claims.Name,
            roleType: Claims.Role);

        identity.SetClaim(Claims.Subject, await userManager.GetUserIdAsync(user))
                .SetClaim(Claims.Email, await userManager.GetEmailAsync(user))
                .SetClaim(Claims.Name, await userManager.GetUserNameAsync(user))
                .SetClaim(Claims.PreferredUsername, await userManager.GetUserNameAsync(user))
                .SetClaims(Claims.Role, [.. await userManager.GetRolesAsync(user)]);

        identity.AddClaims(await claimsUsuario.ObtenerAsync(user, cancellationToken));

        // Sello de seguridad de la cuenta al emitir: no tiene destino (GetDestinations), así que no viaja en los access ni
        // en los ID tokens, solo en el código de autorización y el refresh token, donde lo comprueba Exchange.
        if (userManager.SupportsUserSecurityStamp)
        {
            identity.SetClaim(userManager.Options.ClaimsIdentity.SecurityStampClaimType, await userManager.GetSecurityStampAsync(user));
        }

        return identity;
    }

    /// <summary>
    /// El sello de seguridad guardado en el código o el refresh token es el actual de la cuenta. Un token sin sello (emitido
    /// antes de guardarlo) no se acepta: la persona vuelve a iniciar sesión.
    /// </summary>
    private async Task<bool> SelloVigenteAsync(IrregularVerbs.Domain.Usuario.Usuario user, ClaimsPrincipal principal)
    {
        if (!userManager.SupportsUserSecurityStamp)
        {
            return true;
        }

        string? sello = principal.GetClaim(userManager.Options.ClaimsIdentity.SecurityStampClaimType);

        return sello is not null && sello == await userManager.GetSecurityStampAsync(user);
    }

    private static IEnumerable<string> GetDestinations(Claim claim)
    {
        switch (claim.Type)
        {
            case Claims.Name or Claims.PreferredUsername:
                yield return Destinations.AccessToken;
                if (claim.Subject!.HasScope(Scopes.Profile))
                {
                    yield return Destinations.IdentityToken;
                }
                yield break;

            case Claims.Email:
                yield return Destinations.AccessToken;
                if (claim.Subject!.HasScope(Scopes.Email))
                {
                    yield return Destinations.IdentityToken;
                }
                yield break;

            case Claims.Role:
                yield return Destinations.AccessToken;
                if (claim.Subject!.HasScope(Scopes.Roles))
                {
                    yield return Destinations.IdentityToken;
                }
                yield break;

            case "AspNet.Identity.SecurityStamp":
                yield break;

            default:
                yield return Destinations.AccessToken;
                yield break;
        }
    }
}
