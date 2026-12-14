using IrregularVerbs.Application.Behaviours.Authorization;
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
    /// El Administrador corrige el nombre, los apellidos y el correo de una cuenta (E01-HU14). El Administrador no puede editar su
    /// propia cuenta. La contraseña, el bloqueo y los roles tienen sus propias operaciones.
    /// <list type="bullet">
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
            // E01-HU14 RN6: el Administrador no gestiona los datos de su propia cuenta.
            if (request.IdUsuario == await this.currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("UsuarioNoPuedeGestionarSuCuenta", string.Empty, null);
            }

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

            if (cambiaCorreo)
            {
                CorreoCuenta.Validar(email);
                await CorreoCuenta.ComprobarLibreAsync(this.userManager, email, cuenta.Id);
            }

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

            // Dentro de la transacción: si el envío falla, la cuenta queda como estaba (R11).
            if (cambiaCorreo && this.autenticacionSettings.ExigeConfirmarEmail)
            {
                await CorreoCuenta.EnviarConfirmacionAsync(this.userManager, this.emailSender, this.direccionPublica, this.logger, this.timeProvider, cuenta, email);
            }

            return Unit.Value;
        }
    }
}
