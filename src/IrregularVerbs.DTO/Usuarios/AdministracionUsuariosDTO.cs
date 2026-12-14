using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Err = IrregularVerbs.Idioma.Recursos.Errores;
using Res = IrregularVerbs.Idioma.Recursos.Textos;

namespace IrregularVerbs.DTO.Usuarios
{
    /// <summary>Respuesta de <c>GET /api/usuarios</c>: la configuración que condiciona la pantalla y todas las cuentas.</summary>
    public class AdministracionUsuariosDTO
    {
        /// <summary>Hay usuarios locales (Autenticacion:LocalUsers): el alta pide contraseña y se puede exigir cambiarla.</summary>
        public bool UsuariosLocales { get; set; }

        /// <summary>
        /// Hay un proveedor de correo real: se puede generar la contraseña y enviarla por correo (alta y restablecimiento).
        /// </summary>
        public bool EnvioCorreoDisponible { get; set; }

        /// <summary>
        /// La instalación exige confirmar el correo (Autenticacion:ConfirmarEmail:RequiereConfirmarEmail): cambiar el correo de una cuenta la
        /// deja pendiente de confirmar y se puede reenviar la confirmación.
        /// </summary>
        public bool ExigeConfirmarEmail { get; set; }

        /// <summary>Todos los roles de la plataforma (ver <c>Rol</c>), para el modal de gestión de roles.</summary>
        public List<string> RolesDisponibles { get; set; } = new();

        public List<UsuarioAdministracionDTO> Usuarios { get; set; } = new();
    }

    /// <summary>
    /// Situación de una cuenta para la administración (E01-HU13). Una cuenta está en una sola, con el mismo orden que el
    /// inicio de sesión: inactiva, pendiente de confirmar el correo, bloqueada temporalmente y, si no, activa.
    /// </summary>
    public enum SituacionCuenta
    {
        Activa,
        Inactiva,
        BloqueadaTemporalmente,
        PendienteConfirmarCorreo,
    }

    /// <summary>Una cuenta en la pantalla de administración de usuarios, en cualquier estado.</summary>
    public class UsuarioAdministracionDTO
    {
        public int IdUsuario { get; set; }

        public string Email { get; set; } = string.Empty;

        /// <summary>Nombre y apellidos, o el email si el nombre está vacío (para mostrar).</summary>
        public string NombreCompleto { get; set; } = string.Empty;

        /// <summary>Nombre, tal como está guardado (para el formulario de edición).</summary>
        public string Nombre { get; set; } = string.Empty;

        public string? Apellidos { get; set; }

        public DateTime FechaAlta { get; set; }

        public bool EmailConfirmado { get; set; }

        /// <summary>Situación de la cuenta (una sola; «inactiva» prevalece sobre las demás).</summary>
        public SituacionCuenta Situacion { get; set; }

        /// <summary>Fin del bloqueo temporal por intentos fallidos, o null si no está bloqueada ahora mismo.</summary>
        public DateTimeOffset? BloqueadoHasta { get; set; }

        public bool TienePassword { get; set; }

        public bool DebeCambiarPassword { get; set; }

        /// <summary>Proveedores externos vinculados (Microsoft, Google).</summary>
        public List<string> Proveedores { get; set; } = new();

        public List<string> Roles { get; set; } = new();

        /// <summary>Es la cuenta de quien consulta: no puede desactivarse a sí misma.</summary>
        public bool EsCuentaPropia { get; set; }
    }

    /// <summary>Petición de <c>POST /api/usuarios</c>: alta de una cuenta por el Administrador.</summary>
    public class CrearUsuarioRequest
    {
        [Display(Name = nameof(Res.UsuariosEmailEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [EmailAddress(ErrorMessageResourceName = nameof(Err.Error_Email), ErrorMessageResourceType = typeof(Err))]
        // El correo es el nombre de usuario: sin acentos ni otros caracteres que Identity no admite (NombreUsuario).
        [RegularExpression(IrregularVerbs.Shared.NombreUsuario.Patron, ErrorMessageResourceName = nameof(Err.Error_SinAcentos), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string Email { get; set; } = string.Empty;

        [Display(Name = nameof(Res.UsuariosNombreEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = nameof(Res.UsuariosApellidosEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string? Apellidos { get; set; }

        /// <summary>
        /// Contraseña inicial escrita por el Administrador. Obligatoria con usuarios locales, salvo que se envíe por correo
        /// (<see cref="EnviarCredencialesPorCorreo"/>); sin usuarios locales no se admite.
        /// </summary>
        [Display(Name = nameof(Res.UsuariosPasswordEtiqueta), ResourceType = typeof(Res))]
        [StringLength(100, MinimumLength = 6, ErrorMessageResourceName = nameof(Err.MinMaxValidation), ErrorMessageResourceType = typeof(Err))]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        /// <summary>
        /// Repetición de la contraseña: solo existe para validar el formulario. No viaja al servidor.
        /// </summary>
        [Display(Name = nameof(Res.UsuariosConfirmarPasswordEtiqueta), ResourceType = typeof(Res))]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessageResourceName = nameof(Err.CompararPassword), ErrorMessageResourceType = typeof(Err))]
        [JsonIgnore]
        public string? ConfirmarPassword { get; set; }

        /// <summary>
        /// En lugar de escribir la contraseña, generar una aleatoria y enviarla por correo a la persona, que tendrá que
        /// cambiarla en su primer inicio de sesión. Requiere usuarios locales y un proveedor de correo real.
        /// </summary>
        public bool EnviarCredencialesPorCorreo { get; set; }

        /// <summary>
        /// Perfiles (roles) con los que se crea la cuenta (E01-HU08). Opcional: vacía, la cuenta nace sin perfiles.
        /// </summary>
        [Display(Name = nameof(Res.UsuariosPerfilesEtiqueta), ResourceType = typeof(Res))]
        public List<string> Roles { get; set; } = new();
    }

    /// <summary>Petición de <c>PUT /api/usuarios/{idUsuario}</c>: nombre, apellidos y correo de la cuenta que edita el Administrador.</summary>
    public class EditarUsuarioRequest
    {
        [Display(Name = nameof(Res.UsuariosEmailEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [EmailAddress(ErrorMessageResourceName = nameof(Err.Error_Email), ErrorMessageResourceType = typeof(Err))]
        // El correo es el nombre de usuario: sin acentos ni otros caracteres que Identity no admite (NombreUsuario).
        [RegularExpression(IrregularVerbs.Shared.NombreUsuario.Patron, ErrorMessageResourceName = nameof(Err.Error_SinAcentos), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string Email { get; set; } = string.Empty;

        [Display(Name = nameof(Res.UsuariosNombreEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = nameof(Res.UsuariosApellidosEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [MaxLength(200, ErrorMessageResourceName = nameof(Err.Error_MaxLength), ErrorMessageResourceType = typeof(Err))]
        public string? Apellidos { get; set; }
    }

    /// <summary>
    /// Petición de <c>POST /api/usuarios/{idUsuario}/password</c>: contraseña nueva que fija el Administrador (E01-HU15 R7). No se
    /// envía ningún correo. La coincidencia de las dos escrituras la comprueba el formulario.
    /// </summary>
    public class FijarPasswordUsuarioRequest
    {
        [Display(Name = nameof(Res.UsuariosPasswordEtiqueta), ResourceType = typeof(Res))]
        [Required(ErrorMessageResourceName = nameof(Err.Error_Required), ErrorMessageResourceType = typeof(Err))]
        [StringLength(100, MinimumLength = 6, ErrorMessageResourceName = nameof(Err.MinMaxValidation), ErrorMessageResourceType = typeof(Err))]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        /// <summary>Repetición de la contraseña: solo existe para validar el formulario. No viaja al servidor.</summary>
        [Display(Name = nameof(Res.UsuariosConfirmarPasswordEtiqueta), ResourceType = typeof(Res))]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessageResourceName = nameof(Err.CompararPassword), ErrorMessageResourceType = typeof(Err))]
        [JsonIgnore]
        public string? ConfirmarPassword { get; set; }

        /// <summary>La persona tendrá que cambiarla en su siguiente acceso con contraseña.</summary>
        [Display(Name = nameof(Res.UsuariosFijarPasswordExigirCambio), ResourceType = typeof(Res))]
        public bool ExigirCambio { get; set; } = true;
    }

    public class CrearUsuarioResultadoDTO
    {
        public int IdUsuario { get; set; }
    }

    /// <summary>Petición de <c>PUT /api/usuarios/{idUsuario}/roles</c>: el conjunto final de roles de la cuenta.</summary>
    public class ActualizarRolesUsuarioRequest
    {
        public List<string> Roles { get; set; } = new();
    }

    /// <summary>Roles que tiene una cuenta tras actualizarlos.</summary>
    public class RolesUsuarioDTO
    {
        public List<string> Roles { get; set; } = new();
    }
}
