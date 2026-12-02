using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbsWeb.InfrastructureWeb;

/// <summary>
/// Claims de la persona que se añaden a la cookie y al access token (además de los de identidad y los roles): los
/// guardados en la cuenta (<c>AspNetUserClaims</c>, <see cref="UserManager{TUser}.GetClaimsAsync"/>) más los calculados
/// por todos los <see cref="IProveedorClaimsUsuario"/> registrados. Descarta los de tipo reservado vengan del origen que
/// vengan, para que nadie pueda darse un rol ni suplantar una identidad mediante un claim, y deja un aviso en el log.
/// </summary>
public class ClaimsUsuario
{
    private const string OrigenCuenta = "AspNetUserClaims";

    private static readonly string[] TiposReservados =
    [
        "sub", "name", "preferred_username", "email", "email_verified", "role", "amr",
        ClaimTypes.NameIdentifier, ClaimTypes.Name, ClaimTypes.Email, ClaimTypes.Role,
        "AspNet.Identity.SecurityStamp",
    ];

    /// <summary>Prefijo de los claims privados de OpenIddict (scopes, recursos, autorización...).</summary>
    private const string PrefijoReservado = "oi_";

    private readonly UserManager<UsuarioDominio> userManager;
    private readonly IEnumerable<IProveedorClaimsUsuario> proveedores;
    private readonly HashSet<string> tiposReservados;
    private readonly ILogger<ClaimsUsuario> logger;

    public ClaimsUsuario(
        UserManager<UsuarioDominio> userManager,
        IEnumerable<IProveedorClaimsUsuario> proveedores,
        IOptions<IdentityOptions> identityOptions,
        ILogger<ClaimsUsuario> logger)
    {
        this.userManager = userManager;
        this.proveedores = proveedores;
        this.logger = logger;

        ClaimsIdentityOptions claimsIdentity = identityOptions.Value.ClaimsIdentity;

        this.tiposReservados = new HashSet<string>(TiposReservados, StringComparer.OrdinalIgnoreCase)
        {
            claimsIdentity.UserIdClaimType,
            claimsIdentity.UserNameClaimType,
            claimsIdentity.EmailClaimType,
            claimsIdentity.RoleClaimType,
            claimsIdentity.SecurityStampClaimType,
        };
    }

    public async Task<IReadOnlyList<Claim>> ObtenerAsync(UsuarioDominio usuario, CancellationToken cancellationToken = default)
    {
        var resultado = new List<Claim>();

        if (this.userManager.SupportsUserClaim)
        {
            this.Incorporar(resultado, await this.userManager.GetClaimsAsync(usuario), OrigenCuenta, usuario);
        }

        foreach (IProveedorClaimsUsuario proveedor in this.proveedores)
        {
            this.Incorporar(resultado, await proveedor.ObtenerClaimsAsync(usuario, cancellationToken), proveedor.GetType().Name, usuario);
        }

        return resultado;
    }

    private void Incorporar(List<Claim> destino, IEnumerable<Claim>? claims, string origen, UsuarioDominio usuario)
    {
        foreach (Claim claim in claims ?? [])
        {
            if (this.tiposReservados.Contains(claim.Type) || claim.Type.StartsWith(PrefijoReservado, StringComparison.OrdinalIgnoreCase))
            {
                this.logger.LogWarning(
                    "Claim de tipo reservado '{TipoClaim}' descartado (origen: {Origen}, usuario {IdUsuario}).",
                    claim.Type, origen, usuario.Id);

                continue;
            }

            destino.Add(claim);
        }
    }
}
