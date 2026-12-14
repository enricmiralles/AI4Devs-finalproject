using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;
using ValidationException = IrregularVerbs.Shared.Exceptions.ValidationException;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// El Administrador corrige el nombre, los apellidos, el correo y los perfiles (roles) de una cuenta, todo en una sola acción
    /// (E01-HU14 R13): se comprueban todas las reglas antes de escribir y, si alguna falla, no se guarda nada. La contraseña y el
    /// estado de la cuenta tienen sus propias operaciones.
    /// <list type="bullet">
    /// <item>En su propia cuenta el Administrador corrige su nombre y apellidos y se da o se quita el perfil de profesor (E01-HU14
    /// RN6, E01-HU09 RN4), pero no cambia su correo (<c>UsuarioNoPuedeGestionarSuCuenta</c>) ni se quita el perfil de administrador
    /// (<c>RolAdministradorPropio</c>).</item>
    /// <item>Los perfiles (<see cref="EditarUsuarioRequest.Roles"/>) son el conjunto final que tendrá la cuenta; con <c>null</c> no
    /// se tocan. Quitar el de administrador exige que quede otra cuenta administradora activa (E01-HU18 RN7), así que el command se
    /// ejecuta serializable: dos retiradas simultáneas no pueden dejar la plataforma sin administrador. Si cambia algún perfil se
    /// renueva el sello de seguridad y se cierran las sesiones de la cuenta; sin cambios, no.</item>
    /// <item>El correo solo cambia si es distinto del actual (sin espacios y sin distinguir mayúsculas): tiene las mismas reglas
    /// que en el alta y no puede ser el de otra cuenta. Es también el nombre de usuario.</item>
    /// <item>Al cambiarlo se renueva el sello de seguridad: se cierran las sesiones de la cuenta y dejan de valer los enlaces de
    /// confirmación y de recuperación enviados antes.</item>
    /// <item>Si la instalación exige confirmar el correo, la cuenta queda pendiente y recibe el correo de confirmación en la
    /// dirección nueva dentro de la transacción: si no se puede enviar, no cambia nada. No se avisa a la persona ni al correo
    /// anterior.</item>
    /// </list>
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    [TransactionLevel(Level = TransactionLevel.Serializable)]
    public class EditarUsuarioCommand : IRequest<Unit>
    {
        public EditarUsuarioCommand(int idUsuario, EditarUsuarioRequest datos)
        {
            this.IdUsuario = idUsuario;
            this.Datos = datos;
        }

        public int IdUsuario { get; private set; }

        public EditarUsuarioRequest Datos { get; private set; }
    }

    public class EditarUsuarioCommandHandler : IRequestHandler<EditarUsuarioCommand, Unit>
    {
        private const int LongitudMaxima = 200;

        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;
        private readonly AutenticacionSettings autenticacionSettings;
        private readonly IEmailSender<UsuarioDominio> emailSender;
        private readonly IDireccionPublica direccionPublica;
        private readonly TimeProvider timeProvider;
        private readonly ILogger<EditarUsuarioCommandHandler> logger;

        public EditarUsuarioCommandHandler(
            UserManager<UsuarioDominio> userManager,
            ICurrentUser currentUser,
            IOptions<AutenticacionSettings> autenticacionSettings,
            IEmailSender<UsuarioDominio> emailSender,
            IDireccionPublica direccionPublica,
            TimeProvider timeProvider,
            ILogger<EditarUsuarioCommandHandler> logger)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
            this.autenticacionSettings = autenticacionSettings.Value;
            this.emailSender = emailSender;
            this.direccionPublica = direccionPublica;
            this.timeProvider = timeProvider;
            this.logger = logger;
        }

        public async Task<Unit> Handle(EditarUsuarioCommand request, CancellationToken cancellationToken)
        {
            EditarUsuarioRequest datos = request.Datos;
            string nombre = (datos.Nombre ?? string.Empty).Trim();
            string apellidos = (datos.Apellidos ?? string.Empty).Trim();
            string email = CorreoCuenta.Normalizar(datos.Email);

            // Las mismas reglas que los atributos del DTO: la API se puede llamar sin el formulario.
            if (nombre.Length == 0 || apellidos.Length == 0)
            {
                throw new ValidationException("UsuarioDatosObligatorios", string.Empty, null);
            }

            if (nombre.Length > LongitudMaxima || apellidos.Length > LongitudMaxima || email.Length > LongitudMaxima)
            {
                throw new ValidationException("UsuarioDatosLongitud", string.Empty, null);
            }

            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            // Solo es un cambio de correo si es distinto del actual (R10): guardar sin cambiarlo no toca la confirmación ni las sesiones.
            bool cambiaCorreo = !string.Equals(email, CorreoCuenta.Normalizar(cuenta.Email), StringComparison.Ordinal);

            // E01-HU14 RN6: el Administrador corrige su nombre y sus apellidos, pero no cambia su propio correo.
            if (cambiaCorreo && cuenta.Id == await this.currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("UsuarioNoPuedeGestionarSuCuenta", string.Empty, null);
            }

            if (cambiaCorreo)
            {
                CorreoCuenta.Validar(email);
                await CorreoCuenta.ComprobarLibreAsync(this.userManager, email, cuenta.Id);
            }

            // Todas las reglas de los perfiles, antes de escribir nada.
            PerfilesCuenta.Cambio perfiles = await PerfilesCuenta.PrepararAsync(this.userManager, this.currentUser, cuenta, datos.Roles, cancellationToken);

            cuenta.ActualizarDatos(nombre, apellidos);

            if (cambiaCorreo)
            {
                // El correo es el nombre de usuario. Los dos renuevan el sello de seguridad (sesiones y enlaces anteriores).
                CuentaAdministrada.Comprobar(await this.userManager.SetEmailAsync(cuenta, email));
                CuentaAdministrada.Comprobar(await this.userManager.SetUserNameAsync(cuenta, email));

                // SetEmailAsync deja el correo sin confirmar: sin exigirlo la instalación, el cambio se aplica enseguida (R6, R7).
                cuenta.EmailConfirmed = !this.autenticacionSettings.ExigeConfirmarEmail;
            }

            CuentaAdministrada.Comprobar(await this.userManager.UpdateAsync(cuenta));

            // El cambio de correo ya renovó el sello de seguridad: no hace falta una segunda vez.
            await PerfilesCuenta.AplicarAsync(this.userManager, cuenta, perfiles, renovarSello: !cambiaCorreo);

            // Dentro de la transacción: si el envío falla, la cuenta queda como estaba (R11).
            if (cambiaCorreo && this.autenticacionSettings.ExigeConfirmarEmail)
            {
                await CorreoCuenta.EnviarConfirmacionAsync(this.userManager, this.emailSender, this.direccionPublica, this.logger, this.timeProvider, cuenta, email);
            }

            return Unit.Value;
        }
    }
}
