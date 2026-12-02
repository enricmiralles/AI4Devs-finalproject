using Microsoft.AspNetCore.DataProtection;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    /// <summary>
    /// Token cifrado y con caducidad (30 minutos) que identifica a una cuenta en una página de cuenta a la que se llega tras
    /// demostrar ser su titular (contraseña correcta o proveedor externo vinculado). Así la página puede actuar sobre esa
    /// cuenta sin pedir nada más ni revelar qué emails existen. Cada uso tiene su propio propósito: un token de una página
    /// no sirve para otra.
    /// </summary>
    public abstract class TokenCuenta
    {
        private static readonly TimeSpan Vigencia = TimeSpan.FromMinutes(30);

        private readonly ITimeLimitedDataProtector protector;

        protected TokenCuenta(IDataProtectionProvider dataProtectionProvider, string proposito)
        {
            this.protector = dataProtectionProvider.CreateProtector(proposito).ToTimeLimitedDataProtector();
        }

        public string Emitir(string userId) => this.protector.Protect(userId, Vigencia);

        /// <summary>Identificador de la cuenta, o null si el token no es válido o ha caducado.</summary>
        public string? Leer(string? token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            try
            {
                return this.protector.Unprotect(token);
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                return null;
            }
        }
    }

    /// <summary>Token de la página "Confirma tu correo electrónico".</summary>
    public sealed class TokenCorreoSinConfirmar(IDataProtectionProvider dataProtectionProvider)
        : TokenCuenta(dataProtectionProvider, "IrregularVerbs.CorreoSinConfirmar");

    /// <summary>Token de la página "Cambia tu contraseña", cuando el Administrador ha exigido el cambio.</summary>
    public sealed class TokenCambioPassword(IDataProtectionProvider dataProtectionProvider)
        : TokenCuenta(dataProtectionProvider, "IrregularVerbs.CambioPassword");
}
