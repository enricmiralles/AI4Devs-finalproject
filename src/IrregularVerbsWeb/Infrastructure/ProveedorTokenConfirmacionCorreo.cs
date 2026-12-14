using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;

namespace IrregularVerbsWeb.InfrastructureWeb
{
    /// <summary>Opciones del <see cref="ProveedorTokenConfirmacionCorreo"/>.</summary>
    public sealed class ProveedorTokenConfirmacionCorreoOptions
    {
        /// <summary>Tiempo que vale un token desde que se genera (<c>Autenticacion:ConfirmarEmail:MinutosEnlace</c>).</summary>
        public TimeSpan Duracion { get; set; } = TimeSpan.FromMinutes(30);
    }

    /// <summary>
    /// Proveedor de los tokens del enlace de confirmación del correo (E01-HU17, R4), con su propia duración (ver
    /// <see cref="ProveedorTokenConDuracion"/>). Lo usan todos los correos de confirmación: alta, cambio de correo, registro y
    /// reenvío. Es el <c>EmailConfirmationTokenProvider</c> de Identity.
    /// </summary>
    public sealed class ProveedorTokenConfirmacionCorreo(
        IDataProtectionProvider proteccionDatos,
        IOptions<ProveedorTokenConfirmacionCorreoOptions> opciones,
        TimeProvider reloj) : ProveedorTokenConDuracion(proteccionDatos, Nombre, opciones.Value.Duracion, reloj)
    {
        /// <summary>Nombre con el que se registra en Identity.</summary>
        public const string Nombre = "ConfirmacionCorreo";
    }
}
