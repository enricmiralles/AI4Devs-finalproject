using System.Security.Claims;
using Microsoft.Extensions.Configuration;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    /// <summary>
    /// Proveedores externos con los que se puede iniciar sesión. La lista es fija: no se deduce de los esquemas de
    /// autenticación registrados, porque algunos no son proveedores de login (p. ej. los que registra una librería
    /// con nombre visible solo para publicar metadatos). Un proveedor nuevo se añade aquí con la
    /// clave de configuración que lo activa, la misma que usa <c>Program.cs</c> para registrarlo en OpenIddict.
    /// </summary>
    public static class ProveedoresLoginExterno
    {
        // Esquema de autenticación (nombre del proveedor en OpenIddict), clave cuyo valor lo activa y claim con el que el
        // proveedor indica que ha verificado el email. Microsoft no envía email_verified: solo xms_edov (el dominio del
        // email es de la organización), un claim opcional que hay que activar en el registro de la aplicación de Entra ID.
        private static readonly (string Esquema, string ClaveConfiguracion, string ClaimCorreoVerificado)[] Proveedores =
        [
            ("Microsoft", "Microsoft:Authentication:ClientId", "xms_edov"),
            ("Google", "Google:Authentication:ClientId", "email_verified"),
        ];

        /// <summary>Claims que indican que el proveedor ha verificado el email (uno por proveedor).</summary>
        public static IReadOnlyList<string> ClaimsCorreoVerificado { get; } = Proveedores.Select(p => p.ClaimCorreoVerificado).Distinct().ToArray();

        /// <summary>Esquemas de los proveedores con su clave informada en la configuración.</summary>
        public static IReadOnlyList<string> Configurados(IConfiguration configuration)
            => Proveedores
                .Where(proveedor => !string.IsNullOrEmpty(configuration[proveedor.ClaveConfiguracion]))
                .Select(proveedor => proveedor.Esquema)
                .ToArray();

        /// <summary>
        /// True si el proveedor indica en su claim propio que ha verificado el email de la identidad externa. Sin esa
        /// garantía, el email no sirve para vincular la identidad a una cuenta existente ni para crear una cuenta: cualquiera
        /// podría registrar en el proveedor un email ajeno.
        /// </summary>
        public static bool CorreoVerificado(string proveedor, ClaimsPrincipal principal)
        {
            string? claim = Proveedores
                .Where(p => string.Equals(p.Esquema, proveedor, StringComparison.OrdinalIgnoreCase))
                .Select(p => p.ClaimCorreoVerificado)
                .FirstOrDefault();
            string? valor = claim is null ? null : principal.FindFirst(claim)?.Value;

            return string.Equals(valor, "true", StringComparison.OrdinalIgnoreCase) || valor == "1";
        }
    }
}
