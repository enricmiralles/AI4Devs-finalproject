using System.Security.Claims;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.Interfaces
{
    /// <summary>
    /// Punto de extensión: calcula claims de una persona a partir del dominio (p. ej. a partir de una relación de
    /// <c>Usuario</c> con otro agregado). Se registran 0..n implementaciones (scoped) y sus claims se añaden a la cookie
    /// de sesión (y por tanto a WebAssembly) y al access token, al iniciar sesión, al renovar el token y en la
    /// revalidación periódica de la sesión. No se guardan en ningún sitio.
    /// <para>
    /// Los claims de tipo reservado (identidad, rol, <c>oi_*</c>...) se descartan con un aviso en el log. Una excepción
    /// del proveedor no se oculta: el inicio de sesión o la renovación fallan, para no emitir sesiones con datos
    /// incompletos. Los claims deben ser pocos y pequeños (identificadores, no listas largas). Un claim puede estar
    /// desactualizado hasta la siguiente revalidación de la cookie o la caducidad del token: una regla que necesite el
    /// valor al momento lo consulta en el dominio desde el handler.
    /// </para>
    /// </summary>
    /// <example>
    /// Ejemplo de proveedor que calcula un claim desde una relación de <c>Usuario</c> (<c>IdDepartamento</c> es
    /// hipotético; inicialmente no hay ninguno):
    /// <code>
    /// public class ProveedorClaimsDepartamento : IProveedorClaimsUsuario
    /// {
    ///     public Task&lt;IEnumerable&lt;Claim&gt;&gt; ObtenerClaimsAsync(Usuario usuario, CancellationToken ct)
    ///         =&gt; Task.FromResult&lt;IEnumerable&lt;Claim&gt;&gt;([new Claim("departamento", usuario.IdDepartamento.ToString())]);
    /// }
    /// // services.AddScoped&lt;IProveedorClaimsUsuario, ProveedorClaimsDepartamento&gt;();
    /// </code>
    /// </example>
    public interface IProveedorClaimsUsuario
    {
        Task<IEnumerable<Claim>> ObtenerClaimsAsync(UsuarioDominio usuario, CancellationToken cancellationToken);
    }
}
