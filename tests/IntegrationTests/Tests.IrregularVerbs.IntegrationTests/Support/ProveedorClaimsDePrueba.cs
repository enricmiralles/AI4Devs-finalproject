using System.Collections.Concurrent;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>
    /// <see cref="IProveedorClaimsUsuario"/> de prueba, registrado por la factoría: emite solo los claims que cada test
    /// fija para su cuenta (por id), así que no afecta a las demás cuentas de la colección.
    /// </summary>
    public sealed class ProveedorClaimsDePrueba : IProveedorClaimsUsuario
    {
        private readonly ConcurrentDictionary<int, Claim[]> claimsPorUsuario = new();

        /// <summary>Fija (sustituye) los claims que el proveedor calcula para la cuenta.</summary>
        public void Fijar(int idUsuario, params Claim[] claims) => this.claimsPorUsuario[idUsuario] = claims;

        /// <summary>El proveedor deja de emitir claims para la cuenta.</summary>
        public void Quitar(int idUsuario) => this.claimsPorUsuario.TryRemove(idUsuario, out _);

        public Task<IEnumerable<Claim>> ObtenerClaimsAsync(UsuarioDominio usuario, CancellationToken cancellationToken)
        {
            return Task.FromResult<IEnumerable<Claim>>(this.claimsPorUsuario.TryGetValue(usuario.Id, out Claim[]? claims) ? claims : []);
        }
    }
}
