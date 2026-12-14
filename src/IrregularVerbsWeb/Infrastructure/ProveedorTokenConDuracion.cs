using System.Security.Cryptography;
using IrregularVerbs.Domain.Usuario;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbsWeb.InfrastructureWeb
{
    /// <summary>
    /// Base de los proveedores de token de un enlace de un solo uso con una duración propia (recuperación de contraseña, E01-HU04
    /// R5, y confirmación del correo, E01-HU17 R4). Hace lo mismo que <c>DataProtectorTokenProvider</c> (token cifrado con fecha,
    /// cuenta, propósito y sello de seguridad), pero con una duración propia y el <see cref="TimeProvider"/> de la aplicación,
    /// que Identity no admite, para poder probar la caducidad con el reloj de pruebas. Al llevar el sello de seguridad, el token
    /// deja de valer cuando este cambia.
    /// </summary>
    public abstract class ProveedorTokenConDuracion : IUserTwoFactorTokenProvider<Usuario>
    {
        private readonly IDataProtector protector;
        private readonly TimeSpan duracion;
        private readonly TimeProvider reloj;

        /// <summary>El <paramref name="nombre"/> es el del proveedor en Identity y el propósito de su protector de datos.</summary>
        protected ProveedorTokenConDuracion(IDataProtectionProvider proteccionDatos, string nombre, TimeSpan duracion, TimeProvider reloj)
        {
            this.protector = proteccionDatos.CreateProtector(nombre);
            this.duracion = duracion;
            this.reloj = reloj;
        }

        public Task<bool> CanGenerateTwoFactorTokenAsync(UserManager<Usuario> manager, Usuario user) => Task.FromResult(false);

        public async Task<string> GenerateAsync(string purpose, UserManager<Usuario> manager, Usuario user)
        {
            using var ms = new MemoryStream();
            using (var escritor = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                escritor.Write(this.reloj.GetUtcNow().UtcTicks);
                escritor.Write(await manager.GetUserIdAsync(user));
                escritor.Write(purpose ?? string.Empty);
                escritor.Write(manager.SupportsUserSecurityStamp ? await manager.GetSecurityStampAsync(user) ?? string.Empty : string.Empty);
            }

            return Convert.ToBase64String(this.protector.Protect(ms.ToArray()));
        }

        public async Task<bool> ValidateAsync(string purpose, string token, UserManager<Usuario> manager, Usuario user)
        {
            try
            {
                using var ms = new MemoryStream(this.protector.Unprotect(Convert.FromBase64String(token)));
                using var lector = new BinaryReader(ms, System.Text.Encoding.UTF8);

                var creado = new DateTimeOffset(lector.ReadInt64(), TimeSpan.Zero);
                if (creado + this.duracion < this.reloj.GetUtcNow())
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
