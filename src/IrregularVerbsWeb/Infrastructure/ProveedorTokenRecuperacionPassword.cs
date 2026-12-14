using IrregularVerbs.Domain.Usuario;
using Microsoft.AspNetCore.DataProtection;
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
    /// Proveedor de los tokens del enlace de recuperación de contraseña (E01-HU04, R5), con su propia duración (ver
    /// <see cref="ProveedorTokenConDuracion"/>). El enlace de confirmación del correo tiene el suyo,
    /// <see cref="ProveedorTokenConfirmacionCorreo"/>.
    /// </summary>
    public sealed class ProveedorTokenRecuperacionPassword(
        IDataProtectionProvider proteccionDatos,
        IOptions<ProveedorTokenRecuperacionPasswordOptions> opciones,
        TimeProvider reloj) : ProveedorTokenConDuracion(proteccionDatos, Nombre, opciones.Value.Duracion, reloj)
    {
        /// <summary>Nombre con el que se registra en Identity.</summary>
        public const string Nombre = "RecuperacionPassword";
    }
}
