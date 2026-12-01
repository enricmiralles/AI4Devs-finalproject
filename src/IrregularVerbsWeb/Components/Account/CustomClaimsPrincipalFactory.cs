using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using IrregularVerbsWeb.InfrastructureWeb;
using System.Security.Claims;

namespace IrregularVerbsWeb.Components.Account;

/// <summary>
/// Genera los claims de la cookie (y del cliente WASM): los de identidad (los mismos tipos y valores que emite la
/// factoría de Identity), los roles de la cuenta y los datos de la persona de <see cref="ClaimsUsuario"/> (guardados en
/// la cuenta y calculados por los proveedores).
/// <para>
/// No llama a la base: su <c>GenerateClaimsAsync</c> lee <c>AspNetUserClaims</c> y <c>AspNetRoleClaims</c> de una vez y
/// sin filtrar, y un claim guardado con el tipo de rol no se distinguiría de un rol real. Hereda de la variante con rol
/// solo para registrarse como factoría de Identity. La revalidación periódica de la cookie
/// (<c>SecurityStampValidator</c>) vuelve a llamarla, así que los datos se recalculan solos.
/// </para>
/// </summary>
public class CustomClaimsPrincipalFactory : UserClaimsPrincipalFactory<IrregularVerbs.Domain.Usuario.Usuario, IdentityRole<int>>
{
    private readonly ClaimsUsuario claimsUsuario;

    public CustomClaimsPrincipalFactory(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        RoleManager<IdentityRole<int>> roleManager,
        IOptions<IdentityOptions> optionsAccessor,
        ClaimsUsuario claimsUsuario)
        : base(userManager, roleManager, optionsAccessor)
    {
        this.claimsUsuario = claimsUsuario;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(IrregularVerbs.Domain.Usuario.Usuario user)
    {
        ClaimsIdentityOptions tipos = this.Options.ClaimsIdentity;

        var identidad = new ClaimsIdentity(IdentityConstants.ApplicationScheme, tipos.UserNameClaimType, tipos.RoleClaimType);

        identidad.AddClaim(new Claim(tipos.UserIdClaimType, await this.UserManager.GetUserIdAsync(user)));
        identidad.AddClaim(new Claim(tipos.UserNameClaimType, (await this.UserManager.GetUserNameAsync(user))!));

        string? email = await this.UserManager.GetEmailAsync(user);

        if (!string.IsNullOrEmpty(email))
        {
            identidad.AddClaim(new Claim(tipos.EmailClaimType, email));
        }

        if (this.UserManager.SupportsUserSecurityStamp)
        {
            identidad.AddClaim(new Claim(tipos.SecurityStampClaimType, await this.UserManager.GetSecurityStampAsync(user)));
        }

        foreach (string rol in await this.UserManager.GetRolesAsync(user))
        {
            identidad.AddClaim(new Claim(tipos.RoleClaimType, rol));
        }

        identidad.AddClaims(await this.claimsUsuario.ObtenerAsync(user));

        return identidad;
    }
}
