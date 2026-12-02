using System.Collections.Generic;

namespace IrregularVerbs.DTO.Usuarios
{
    /// <summary>Respuesta de <c>GET /api/mi-cuenta</c>: datos básicos de la cuenta con sesión iniciada.</summary>
    public class MiCuentaDTO
    {
        public string Email { get; set; } = string.Empty;

        /// <summary>Nombre y apellidos, o el email si el nombre está vacío.</summary>
        public string Nombre { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();
    }
}
