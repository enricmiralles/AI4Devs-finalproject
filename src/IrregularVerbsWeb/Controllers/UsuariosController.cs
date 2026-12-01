using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.AdministracionUsuarios.Queries;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Administración de usuarios: listado de todas las cuentas, alta, edición, eliminación, bloqueo, desbloqueo y cambio de
/// contraseña obligatorio.
/// Reservada al Administrador (lo comprueba el pipeline de MediatR).
/// </summary>
[Route("api/usuarios")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
public class UsuariosController : BaseAPIController
{
    private readonly IMediator mediator;

    public UsuariosController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Todas las cuentas, en cualquier estado, y la configuración que condiciona la pantalla.</summary>
    /// <remarks>Requiere el rol Administrador.</remarks>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuentas de la plataforma y configuración de autenticación (usuarios locales, correo, etc.) que condiciona las acciones disponibles.</response>
    /// <response code="400">Error de negocio o timeout de la base de datos (<c>SQL_Error_Timeout</c>); <c>error.codigoError</c> indica la clave a traducir.</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpGet]
    [ProducesResponseType<RespuestaApi<AdministracionUsuariosDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<AdministracionUsuariosDTO>> Listar(CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ListarUsuariosAdministracionQuery(), cancellationToken));

    /// <summary>Alta de una cuenta (endpoint propio del Administrador, independiente del registro de usuarios).</summary>
    /// <remarks>
    /// Requiere el rol Administrador. Con usuarios locales se indica una contraseña inicial o se pide que se envíe una generada por correo;
    /// sin usuarios locales no lleva contraseña.
    /// </remarks>
    /// <param name="request">Datos de la cuenta a crear.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta creada.</response>
    /// <response code="400">
    /// Email no válido (<c>UsuarioEmailInvalido</c>) o ya en uso (<c>UsuarioEmailEnUso</c>); contraseña obligatoria o de longitud no válida
    /// (<c>UsuarioPasswordObligatoria</c>, <c>UsuarioPasswordLongitud</c>); contraseña o envío por correo indicados cuando no hay usuarios locales
    /// (<c>UsuarioPasswordNoAdmitida</c>); envío por correo sin proveedor de correo real (<c>UsuarioEnvioCorreoNoDisponible</c>) o junto con una
    /// contraseña escrita (<c>UsuarioPasswordConEnvioPorCorreo</c>); o Identity rechaza la creación, con su detalle en <c>mensaje</c> (<c>UsuarioNoCreado</c>).
    /// </response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost]
    [ProducesResponseType<RespuestaApi<CrearUsuarioResultadoDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<CrearUsuarioResultadoDTO>> Crear([FromBody] CrearUsuarioRequest request, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new CrearUsuarioCommand(request ?? new CrearUsuarioRequest()), cancellationToken));

    /// <summary>Modifica los datos personales de la cuenta: nombre, apellidos y teléfono.</summary>
    /// <remarks>Requiere el rol Administrador. El email, la contraseña, el bloqueo y los roles tienen sus propias operaciones.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="request">Datos personales de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta modificada. Sin datos.</response>
    /// <response code="400">
    /// Cuenta inexistente (<c>UsuarioNoEncontrado</c>), nombre o apellidos demasiado largos (<c>UsuarioDatosLongitud</c>), teléfono no válido
    /// (<c>UsuarioTelefonoInvalido</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).
    /// </response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPut("{idUsuario:int}")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Editar(int idUsuario, [FromBody] EditarUsuarioRequest request, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new EditarUsuarioCommand(idUsuario, request ?? new EditarUsuarioRequest()), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Elimina definitivamente la cuenta (independiente de bloquearla).</summary>
    /// <remarks>Requiere el rol Administrador. Una cuenta no puede eliminarse a sí misma.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta eliminada. Sin datos.</response>
    /// <response code="400">
    /// Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeEliminarseASiMismo</c>), otro agregado rechaza el
    /// borrado (con su propia clave) o Identity no puede borrarla (<c>UsuarioNoActualizado</c>).
    /// </response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpDelete("{idUsuario:int}")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Eliminar(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new EliminarUsuarioCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Bloquea la cuenta de forma indefinida.</summary>
    /// <remarks>Requiere el rol Administrador. Una cuenta no puede bloquearse a sí misma.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta bloqueada. Sin datos.</response>
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeBloquearseASiMismo</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("{idUsuario:int}/bloqueo")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Bloquear(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new BloquearUsuarioCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Desbloquea la cuenta (bloqueada por el Administrador o por intentos fallidos).</summary>
    /// <remarks>Requiere el rol Administrador.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta desbloqueada. Sin datos.</response>
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpDelete("{idUsuario:int}/bloqueo")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Desbloquear(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new DesbloquearUsuarioCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Restablece la contraseña con una aleatoria que se envía por correo; habrá que cambiarla al entrar.</summary>
    /// <remarks>Requiere el rol Administrador. Solo es posible con proveedor de correo real y en cuentas con contraseña local.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Contraseña restablecida y enviada por correo. Sin datos.</response>
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>), sin contraseña local (<c>UsuarioSinPasswordLocal</c>), sin proveedor de correo (<c>UsuarioEnvioCorreoNoDisponible</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("{idUsuario:int}/restablecimiento-password")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> RestablecerPassword(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new RestablecerPasswordUsuarioCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>
    /// Fija el conjunto de roles de la cuenta (asigna los nuevos y retira los que faltan) y devuelve los roles resultantes.
    /// </summary>
    /// <remarks>
    /// Requiere el rol Administrador. Se comprueban todas las reglas antes de escribir: si alguna falla, la cuenta conserva todos sus roles.
    /// Los cambios se aplican en el siguiente inicio de sesión o renovación de token de la persona.
    /// </remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="request">Conjunto final de roles que tendrá la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Roles resultantes de la cuenta.</response>
    /// <response code="400">
    /// Cuenta inexistente (<c>UsuarioNoEncontrado</c>), rol desconocido (<c>RolDesconocido</c>) o el Administrador se retira su propio rol
    /// (<c>RolAdministradorPropio</c>).
    /// </response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPut("{idUsuario:int}/roles")]
    [ProducesResponseType<RespuestaApi<RolesUsuarioDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<RolesUsuarioDTO>> ActualizarRoles(int idUsuario, [FromBody] ActualizarRolesUsuarioRequest request, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ActualizarRolesUsuarioCommand(idUsuario, request?.Roles ?? new List<string>()), cancellationToken));

    /// <summary>Exige a la cuenta cambiar su contraseña en el próximo inicio de sesión.</summary>
    /// <remarks>Requiere el rol Administrador. Solo aplica a cuentas con contraseña local.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cambio de contraseña exigido. Sin datos.</response>
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>), sin contraseña local (<c>UsuarioSinPasswordLocal</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("{idUsuario:int}/cambio-password")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> ExigirCambioPassword(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new ExigirCambioPasswordCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }
}
