using System.Security.Cryptography;
using IrregularVerbs.Domain.Usuario;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace IrregularVerbsWeb.InfrastructureWeb
{
    /// <summary>Opciones del <see cref="ProveedorTokenRecuperacionPassword"/>.</summary>
    public sealed class ProveedorTokenRecuperacionPasswordOptions
    {
        /// <summary>Tiempo que vale un token desde que se genera (<c>Autenticacion:RecuperacionPassword:MinutosEnlace</c>).</summary>
        public TimeSpan Duracion { get; set; } = TimeSpan.FromMinutes(30);
    }

    /// <summary>
    /// Proveedor de los tokens del enlace de recuperación de contraseña (E01-HU04, R5). Hace lo mismo que
    /// <c>DataProtectorTokenProvider</c> (token cifrado con fecha, cuenta, propósito y sello de seguridad), pero con una duración
    /// propia —los enlaces de confirmación y de cambio de correo siguen con la de Identity— y el <see cref="TimeProvider"/> de la
    /// aplicación, que Identity no admite, para poder probar la caducidad con el reloj de pruebas.
    /// </summary>
    public sealed class ProveedorTokenRecuperacionPassword(
        IDataProtectionProvider proteccionDatos,
        IOptions<ProveedorTokenRecuperacionPasswordOptions> opciones,
        TimeProvider reloj) : IUserTwoFactorTokenProvider<Usuario>
    {
        /// <summary>Nombre con el que se registra en Identity.</summary>
        public const string Nombre = "RecuperacionPassword";

        private readonly IDataProtector protector = proteccionDatos.CreateProtector(Nombre);

        public Task<bool> CanGenerateTwoFactorTokenAsync(UserManager<Usuario> manager, Usuario user) => Task.FromResult(false);

        public async Task<string> GenerateAsync(string purpose, UserManager<Usuario> manager, Usuario user)
        {
            using var ms = new MemoryStream();
            using (var escritor = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                escritor.Write(reloj.GetUtcNow().UtcTicks);
                escritor.Write(await manager.GetUserIdAsync(user));
                escritor.Write(purpose ?? string.Empty);
                escritor.Write(manager.SupportsUserSecurityStamp ? await manager.GetSecurityStampAsync(user) ?? string.Empty : string.Empty);
            }

            return Convert.ToBase64String(protector.Protect(ms.ToArray()));
        }

        public async Task<bool> ValidateAsync(string purpose, string token, UserManager<Usuario> manager, Usuario user)
        {
            try
            {
                using var ms = new MemoryStream(protector.Unprotect(Convert.FromBase64String(token)));
                using var lector = new BinaryReader(ms, System.Text.Encoding.UTF8);

                var creado = new DateTimeOffset(lector.ReadInt64(), TimeSpan.Zero);
                if (creado + opciones.Value.Duracion < reloj.GetUtcNow())
                {
                    return false;
                }

                if (lector.ReadString() != await manager.GetUserIdAsync(user) || lector.ReadString() != (purpose ?? string.Empty))
                {
                    return false;
                }

                var sello = lector.ReadString();
                var selloActual = manager.SupportsUserSecurityStamp ? await manager.GetSecurityStampAsync(user) ?? string.Empty : string.Empty;

                return sello == selloActual && ms.Position == ms.Length;
            }
            catch (Exception ex) when (ex is CryptographicException or FormatException or EndOfStreamException or ArgumentException)
            {
                // Token manipulado, mal formado o de otra clave: no es válido.
                return false;
            }
        }
    }
}
