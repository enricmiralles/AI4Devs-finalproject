using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace IrregularVerbs.Application.Usuario.Auth.Consentimiento
{
    /// <summary>
    /// Lo que muestra y reenvía la página de consentimiento de OAuth (<c>/Account/Consentimiento</c>).
    /// </summary>
    /// <param name="NombreCliente">Nombre del cliente de OpenIddict que pide acceso (su <c>DisplayName</c>, o el <c>client_id</c>).</param>
    /// <param name="Cuenta">Cuenta con la que se ha iniciado sesión.</param>
    /// <param name="Scopes">Scopes pedidos.</param>
    /// <param name="Campos">Parámetros de la petición de autorización, que el formulario vuelve a enviar a <c>/connect/authorize</c>.</param>
    public sealed record DatosConsentimientoOAuth(
        string NombreCliente,
        string Cuenta,
        IReadOnlyList<string> Scopes,
        IReadOnlyList<KeyValuePair<string, string>> Campos);

    /// <summary>
    /// Token cifrado y de caducidad corta con el que <c>AuthorizationController</c> lleva a la página de consentimiento los
    /// datos de la petición de autorización. Al estar cifrado, no se puede alterar el nombre del cliente ni los permisos que
    /// se muestran. La decisión vuelve a <c>/connect/authorize</c>, que valida de nuevo la petición completa.
    /// </summary>
    public sealed class TokenConsentimientoOAuth(IDataProtectionProvider dataProtectionProvider)
    {
        /// <summary>Campo del formulario con la decisión de la persona y sus valores.</summary>
        public const string CampoDecision = "consentimiento";
        public const string ValorPermitir = "permitir";
        public const string ValorDenegar = "denegar";

        private static readonly TimeSpan Vigencia = TimeSpan.FromMinutes(10);

        private readonly ITimeLimitedDataProtector protector =
            dataProtectionProvider.CreateProtector("IrregularVerbs.ConsentimientoOAuth").ToTimeLimitedDataProtector();

        public string Emitir(DatosConsentimientoOAuth datos) => this.protector.Protect(JsonSerializer.Serialize(datos), Vigencia);

        /// <summary>Los datos del token, o null si no es válido o ha caducado.</summary>
        public DatosConsentimientoOAuth? Leer(string? token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            try
            {
                return JsonSerializer.Deserialize<DatosConsentimientoOAuth>(this.protector.Unprotect(token));
            }
            catch (Exception ex) when (ex is System.Security.Cryptography.CryptographicException or JsonException)
            {
                return null;
            }
        }
    }
}
