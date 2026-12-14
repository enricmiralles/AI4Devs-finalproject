using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.AdministracionUsuarios.Queries;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Administración de usuarios: listado de todas las cuentas, alta, edición, desactivación, reactivación, desbloqueo y
/// cambio de contraseña obligatorio.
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

    /// <summary>Modifica el nombre, los apellidos y el correo de la cuenta.</summary>
    /// <remarks>
    /// Requiere el rol Administrador, que no puede editar su propia cuenta. El correo solo cambia si es distinto del actual; al
    /// cambiarlo se cierran las sesiones de la cuenta (como mucho en el minuto siguiente) y, si la instalación exige confirmar
    /// el correo, la cuenta queda pendiente y recibe el correo de confirmación en la dirección nueva. La contraseña, el estado de
    /// la cuenta y los roles tienen sus propias operaciones.
    /// </remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="request">Datos de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta modificada. Sin datos.</response>
    /// <response code="400">
    /// Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeGestionarSuCuenta</c>), nombre o apellidos sin
    /// rellenar (<c>UsuarioDatosObligatorios</c>) o demasiado largos (<c>UsuarioDatosLongitud</c>), correo no válido
    /// (<c>UsuarioEmailInvalido</c>, <c>UsuarioEmailConAcentos</c>) o de otra cuenta (<c>UsuarioEmailEnUso</c>), correo de confirmación que no
    /// se puede enviar (<c>UsuarioCorreoNoEnviado</c>), o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).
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

    /// <summary>Reenvía el correo de confirmación a una cuenta pendiente de confirmar su correo.</summary>
    /// <remarks>
    /// Requiere el rol Administrador, que no puede reenviarse la confirmación a sí mismo. El enlace enviado antes deja de valer.
    /// </remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Correo enviado. Sin datos.</response>
    /// <response code="400">
    /// Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeGestionarSuCuenta</c>), cuenta que no está pendiente de
    /// confirmar el correo (<c>UsuarioCorreoNoPendiente</c>) o correo que no se puede enviar (<c>UsuarioCorreoNoEnviado</c>).
    /// </response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("{idUsuario:int}/confirmacion-correo")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> ReenviarConfirmacionCorreo(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new ReenviarConfirmacionCorreoUsuarioCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Desactiva la cuenta: deja de poder entrar y conserva todos sus datos.</summary>
    /// <remarks>
    /// Requiere el rol Administrador. Una cuenta no puede desactivarse a sí misma. Las sesiones abiertas se cierran como mucho
    /// en el minuto siguiente. Es idempotente.
    /// </remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta desactivada. Sin datos.</response>
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeDesactivarseASiMismo</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("{idUsuario:int}/desactivacion")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Desactivar(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new DesactivarUsuarioCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Reactiva la cuenta inactiva y levanta su bloqueo temporal, si lo tenía.</summary>
    /// <remarks>Requiere el rol Administrador. Es idempotente.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cuenta reactivada. Sin datos.</response>
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpDelete("{idUsuario:int}/desactivacion")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Reactivar(int idUsuario, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new ReactivarUsuarioCommand(idUsuario), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Desbloquea la cuenta bloqueada temporalmente por intentos fallidos.</summary>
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
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeGestionarSuCuenta</c>), sin contraseña local (<c>UsuarioSinPasswordLocal</c>), sin proveedor de correo (<c>UsuarioEnvioCorreoNoDisponible</c>), correo que no se puede enviar y contraseña sin cambiar (<c>UsuarioPasswordCorreoNoEnviado</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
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

    /// <summary>Fija una contraseña nueva a la cuenta, sin enviar ningún correo.</summary>
    /// <remarks>
    /// Requiere el rol Administrador. No se aplica a la cuenta propia ni depende del proveedor de correo. Cierra las sesiones de la cuenta
    /// y levanta su bloqueo temporal. <c>exigirCambio</c> indica si la persona tendrá que cambiarla en su siguiente acceso con contraseña.
    /// </remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="request">Contraseña nueva (6 caracteres como mínimo) y si hay que cambiarla en el siguiente acceso.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Contraseña fijada. Sin datos.</response>
    /// <response code="400">
    /// Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeGestionarSuCuenta</c>), sin usuarios locales
    /// (<c>UsuarioSinPasswordLocal</c>), contraseña ausente o de longitud no válida (<c>UsuarioPasswordObligatoria</c>,
    /// <c>UsuarioPasswordLongitud</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).
    /// </response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("{idUsuario:int}/password")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> FijarPassword(int idUsuario, [FromBody] FijarPasswordUsuarioRequest request, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new FijarPasswordUsuarioCommand(idUsuario, request), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Exige a la cuenta cambiar su contraseña en el próximo inicio de sesión.</summary>
    /// <remarks>Requiere el rol Administrador. Solo aplica a cuentas con contraseña local.</remarks>
    /// <param name="idUsuario">Identificador de la cuenta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cambio de contraseña exigido. Sin datos.</response>
    /// <response code="400">Cuenta inexistente (<c>UsuarioNoEncontrado</c>), la propia cuenta (<c>UsuarioNoPuedeGestionarSuCuenta</c>), sin contraseña local (<c>UsuarioSinPasswordLocal</c>) o Identity no puede guardar el cambio (<c>UsuarioNoActualizado</c>).</response>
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
