using IrregularVerbs.DTO.Usuarios;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace IrregularVerbsWeb.Components.Account;

// This is a server-side AuthenticationStateProvider that revalidates the security stamp for the connected user
// every minute (Intervalo, the same as the cookie's SecurityStampValidator) an interactive circuit is connected.
internal sealed class IdentityRevalidatingAuthenticationStateProvider    : RevalidatingServerAuthenticationStateProvider, IDisposable
{

    
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<IdentityOptions> _options;
    

    /// <summary>Intervalo de comprobación del sello de seguridad, del circuito y de la cookie (<c>Program.cs</c>).</summary>
    internal static readonly TimeSpan Intervalo = TimeSpan.FromMinutes(1);

    protected override TimeSpan RevalidationInterval => Intervalo;



    public IdentityRevalidatingAuthenticationStateProvider
        (
        ILoggerFactory loggerFactory,
        IServiceScopeFactory scopeFactory,
        IOptions<IdentityOptions> options,
        PersistentComponentState componentState,
        IHttpContextAccessor httpContextAccessor) : base(loggerFactory)
    {
        this._scopeFactory = scopeFactory;
        this._options = options;
        //this._logger = loggerFactory.CreateLogger<IdentityRevalidatingAuthenticationStateProvider>();

       
    }

   

    

    protected override async Task<bool> ValidateAuthenticationStateAsync(
        AuthenticationState authenticationState, CancellationToken cancellationToken)
    {
        // Get the user manager from a new scope to ensure it fetches fresh data
        await using var scope = _scopeFactory.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IrregularVerbs.Domain.Usuario.Usuario>>();
        return await ValidateSecurityStampAsync(userManager, authenticationState.User);
    }

    private async Task<bool> ValidateSecurityStampAsync(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, ClaimsPrincipal principal)
    {
        var user = await userManager.GetUserAsync(principal);
        // Una cuenta inactiva (Usuario.Activa) pierde también la sesión del circuito.
        if (user is not { Activa: true })
        {
            return false;
        }
        else if (!userManager.SupportsUserSecurityStamp)
        {
            return true;
        }
        else
        {
            var principalStamp = principal.FindFirst(_options.Value.ClaimsIdentity.SecurityStampClaimType)?.Value;
            var userStamp = await userManager.GetSecurityStampAsync(user);
            return principalStamp == userStamp;
        }
    }


    
    

}
