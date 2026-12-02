using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using IrregularVerbs.Application.Usuario.Auth.Login;
using OpenIddict.Client.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;
using OpenIddict.Abstractions;
using RecursosApp = IrregularVerbs.Idioma.Textos;



namespace IrregularVerbsWeb.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly UserManager<IrregularVerbs.Domain.Usuario.Usuario> _userManager;
        private readonly SignInManager<IrregularVerbs.Domain.Usuario.Usuario> _signInManager;
        private readonly IStringLocalizer<RecursosApp> _localizer;

        public AuthenticationController(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
            SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager,
            IStringLocalizer<RecursosApp> localizer
                )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _localizer = localizer;
        }

        // Note: this controller uses the same callback action for all providers
        // but for users who prefer using a different action per provider,
        // the following action can be split into separate actions.
        [HttpGet("~/callback/login/{provider}"), HttpPost("~/callback/login/{provider}"), IgnoreAntiforgeryToken]
        public async Task<ActionResult> LogInCallback(string provider)
        {
            // Retrieve the authorization data validated by OpenIddict as part of the callback handling.
            var result = await HttpContext.AuthenticateAsync(OpenIddictClientAspNetCoreDefaults.AuthenticationScheme);

            // Multiple strategies exist to handle OAuth 2.0/OpenID Connect callbacks, each with their pros and cons:
            //
            //   * Directly using the tokens to perform the necessary action(s) on behalf of the user, which is suitable
            //     for applications that don't need a long-term access to the user's resources or don't want to store
            //     access/refresh tokens in a database or in an authentication cookie (which has security implications).
            //     It is also suitable for applications that don't need to authenticate users but only need to perform
            //     action(s) on their behalf by making API calls using the access token returned by the remote server.
            //
            //   * Storing the external claims/tokens in a database (and optionally keeping the essential claims in an
            //     authentication cookie so that cookie size limits are not hit). For the applications that use ASP.NET
            //     Core Identity, the UserManager.SetAuthenticationTokenAsync() API can be used to store external tokens.
            //
            //     Note: in this case, it's recommended to use column encryption to protect the tokens in the database.
            //
            //   * Storing the external claims/tokens in an authentication cookie, which doesn't require having
            //     a user database but may be affected by the cookie size limits enforced by most browser vendors
            //     (e.g Safari for macOS and Safari for iOS/iPadOS enforce a per-domain 4KB limit for all cookies).
            //
            //     Note: this is the approach used here, but the external claims are first filtered to only persist
            //     a few claims like the user identifier. The same approach is used to store the access/refresh tokens.

            // Important: if the remote server doesn't support OpenID Connect and doesn't expose a userinfo endpoint,
            // result.Principal.Identity will represent an unauthenticated identity and won't contain any user claim.
            //
            // Such identities cannot be used as-is to build an authentication cookie in ASP.NET Core (as the
            // antiforgery stack requires at least a name claim to bind CSRF cookies to the user's identity) but
            // the access/refresh tokens can be retrieved using result.Properties.GetTokens() to make API calls.
            //
            // Sin identidad no se puede iniciar sesión: se vuelve al inicio de sesión con el error, como cuando el proveedor
            // devuelve un error (ExternalLogin.razor lo muestra con RemoteError).
            if (result.Principal is not ClaimsPrincipal { Identity.IsAuthenticated: true })
            {
                return LocalRedirect("~/Account/ExternalLogin?RemoteError="
                    + Uri.EscapeDataString(_localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.LoginExternoSinIdentidad)].Value));
            }

            // Build an identity based on the external claims and that will be used to create the authentication cookie.
            var identity = new ClaimsIdentity(
                authenticationType: "ExternalLogin",
                nameType: ClaimTypes.Name,
                roleType: ClaimTypes.Role);

            // By default, OpenIddict will automatically try to map the email/name and name identifier claims from
            // their standard OpenID Connect or provider-specific equivalent, if available. If needed, additional
            // claims can be resolved from the external identity and copied to the final authentication cookie.
            identity.SetClaim(ClaimTypes.Email, result.Principal.GetClaim(ClaimTypes.Email))
                    .SetClaim(ClaimTypes.Name, result.Principal.GetClaim(ClaimTypes.Name))
                    .SetClaim(ClaimTypes.NameIdentifier, result.Principal.GetClaim(ClaimTypes.NameIdentifier));

            // Preserve the registration identifier to be able to resolve it later.
            identity.SetClaim(Claims.Private.RegistrationId, result.Principal.GetClaim(Claims.Private.RegistrationId));

            // Indicación del proveedor de que ha verificado el email (email_verified en Google, xms_edov en Microsoft): sin
            // ella el email no sirve para vincular una cuenta existente ni para crear una (ProveedoresLoginExterno.CorreoVerificado).
            foreach (string claimCorreoVerificado in ProveedoresLoginExterno.ClaimsCorreoVerificado)
            {
                identity.SetClaim(claimCorreoVerificado, result.Principal.GetClaim(claimCorreoVerificado));
            }

            // Important: when using ASP.NET Core Identity and its default UI, the identity created in this action is
            // not directly persisted in the final authentication cookie (called "application cookie" by Identity) but
            // in an intermediate authentication cookie called "external cookie" (the final authentication cookie is
            // later created by Identity's ExternalLogin Razor Page by calling SignInManager.ExternalLoginSignInAsync()).
            //
            // Unfortunately, this process doesn't preserve the claims added here, which prevents flowing claims
            // returned by the external provider down to the final authentication cookie. For scenarios that
            // require that, the claims can be stored in Identity's database by calling UserManager.AddClaimAsync()
            // directly in this action or by scaffolding the ExternalLogin.cshtml page that is part of the default UI:
            // https://learn.microsoft.com/en-us/aspnet/core/security/authentication/social/additional-claims#add-and-update-user-claims.
            //
            // Alternatively, if flowing the claims from the "external cookie" to the "application cookie" is preferred,
            // the default ExternalLogin.cshtml page provided by Identity can be scaffolded to replace the call to
            // SignInManager.ExternalLoginSignInAsync() by a manual sign-in operation that will preserve the claims.
            // For scenarios where scaffolding the ExternalLogin.cshtml page is not convenient, a custom SignInManager
            // with an overridden SignInOrTwoFactorAsync() method can also be used to tweak the default Identity logic.
            //
            // For more information, see https://haacked.com/archive/2019/07/16/external-claims/ and
            // https://stackoverflow.com/questions/42660568/asp-net-core-identity-extract-and-save-external-login-tokens-and-add-claims-to-l/42670559#42670559.
            // Build the authentication properties based on the properties that were added when the challenge was triggered.
            var properties = new AuthenticationProperties(result.Properties.Items)
            {
                RedirectUri = result.Properties.RedirectUri ?? "/",
            };

            // If needed, the tokens returned by the authorization server can be stored in the authentication cookie.
            // To make cookies less heavy, tokens that are not used are filtered out before creating the cookie.
            ////properties.StoreTokens(result.Properties.GetTokens().Where(token => token.Name is
            //    // Preserve the access and refresh tokens returned in the token response, if available.
            //    OpenIddictClientAspNetCoreConstants.Tokens.BackchannelAccessToken or
            //    OpenIddictClientAspNetCoreConstants.Tokens.RefreshToken));
            // If needed, the tokens returned by the authorization server can be stored in the authentication cookie.
            //
            // To make cookies less heavy, tokens that are not used are filtered out before creating the cookie.
            properties.StoreTokens(result.Properties.GetTokens().Where(token => token.Name is
                // Preserve the access, identity and refresh tokens returned in the token response, if available.
                //
                // The expiration date of the access token is also preserved to later determine
                // whether the access token is expired and proactively refresh tokens if necessary.
                OpenIddictClientAspNetCoreConstants.Tokens.BackchannelAccessToken or
                OpenIddictClientAspNetCoreConstants.Tokens.BackchannelAccessTokenExpirationDate or
                OpenIddictClientAspNetCoreConstants.Tokens.BackchannelIdentityToken or
                OpenIddictClientAspNetCoreConstants.Tokens.RefreshToken));

            // Los tokens del proveedor (access, refresh e identity token) se guardan en la cuenta (AspNetUserTokens, sin cifrar)
            // para usarlos después en nombre de la persona: p. ej. llamar a Microsoft Graph con su access token, o a las API de
            // Google Workspace. Inicialmente no se leen; un proyecto que los use SHOULD cifrarlos (Data Protection o cifrado
            // de columna) y pedir al proveedor los scopes que necesite.
            var claimEmail = result.Principal.Claims.Where(c => c.Type == Claims.Email).FirstOrDefault();

            if (claimEmail != null)
            {
                IrregularVerbs.Domain.Usuario.Usuario? user = await _userManager.FindByEmailAsync(claimEmail.Value);

                if (user != null)
                {
                    foreach (AuthenticationToken externalToken in result.Properties.GetTokens())
                    {
                        await _userManager.SetAuthenticationTokenAsync(user, provider, externalToken.Name, externalToken.Value);
                    }
                }
            }

            // Ask the default sign-in handler to return a new cookie and redirect the
            // user agent to the return URL stored in the authentication properties.
            //
            // For scenarios where the default sign-in handler configured in the ASP.NET Core
            // authentication options shouldn't be used, a specific scheme can be specified here.
            return SignIn(new ClaimsPrincipal(identity), properties);
        }
    }
}
