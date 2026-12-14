using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.LogPerformance;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Fija la contraseña de una cuenta a una que escribe el Administrador (E01-HU15 R7) y, según elija, la persona tendrá que
    /// cambiarla en su siguiente acceso con contraseña. No envía ningún correo (RN4): el Administrador se la comunica por su cuenta.
    /// La contraseña anterior deja de servir, se cierran las sesiones abiertas (el sello de seguridad se renueva) y se levanta el
    /// bloqueo temporal (R8). No cambia la situación de la cuenta ni confirma su correo (RN3). No se aplica a la cuenta propia (RN6).
    /// Lleva una contraseña en claro: <see cref="LogPerformanceExcludeContent"/> evita que el cuerpo de la petición y el command
    /// acaben en el log de errores si falla.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    [LogPerformanceExcludeContent]
    public class FijarPasswordUsuarioCommand : IRequest<Unit>
    {
        public FijarPasswordUsuarioCommand(int idUsuario, FijarPasswordUsuarioRequest datos)
        {
            this.IdUsuario = idUsuario;
            this.Datos = datos;
        }

        public int IdUsuario { get; private set; }

        public FijarPasswordUsuarioRequest Datos { get; private set; }
    }

    public class FijarPasswordUsuarioCommandHandler : IRequestHandler<FijarPasswordUsuarioCommand, Unit>
    {
        private const int LongitudMinimaPassword = 6;
        private const int LongitudMaximaPassword = 100;

        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;
        private readonly AutenticacionSettings autenticacionSettings;

        public FijarPasswordUsuarioCommandHandler(
            UserManager<UsuarioDominio> userManager,
            ICurrentUser currentUser,
            IOptions<AutenticacionSettings> autenticacionSettings)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
            this.autenticacionSettings = autenticacionSettings.Value;
        }

        public async Task<Unit> Handle(FijarPasswordUsuarioCommand request, CancellationToken cancellationToken)
        {
            await CuentaAdministrada.RechazarCuentaPropiaAsync(this.currentUser, request.IdUsuario, cancellationToken);

            if (!this.autenticacionSettings.LocalUsers)
            {
                throw new ValidationException("UsuarioSinPasswordLocal", string.Empty, null);
            }

            // Repite las reglas del DTO (la API puede llamarse sin el cliente). RN5: solo la longitud mínima.
            string? password = request.Datos?.Password;

            if (string.IsNullOrEmpty(password))
            {
                throw new ValidationException("UsuarioPasswordObligatoria", string.Empty, null);
            }

            if (password.Length < LongitudMinimaPassword || password.Length > LongitudMaximaPassword)
            {
                throw new ValidationException("UsuarioPasswordLongitud", string.Empty, null);
            }

            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            // ResetPasswordAsync y AddPasswordAsync aplican las reglas de contraseña y renuevan el sello de seguridad.
            CuentaAdministrada.Comprobar(await this.userManager.HasPasswordAsync(cuenta)
                ? await this.userManager.ResetPasswordAsync(cuenta, await this.userManager.GeneratePasswordResetTokenAsync(cuenta), password)
                : await this.userManager.AddPasswordAsync(cuenta, password));

            if (request.Datos!.ExigirCambio)
            {
                cuenta.ExigirCambioPassword();
            }
            else
            {
                cuenta.PasswordCambiada();
            }

            CuentaAdministrada.Comprobar(await this.userManager.UpdateAsync(cuenta));
            CuentaAdministrada.Comprobar(await this.userManager.UpdateSecurityStampAsync(cuenta));

            // Con una contraseña nueva la persona debe poder entrar enseguida, aunque la cuenta estuviera bloqueada (E01-HU02, R8).
            CuentaAdministrada.Comprobar(await LevantarBloqueo.AplicarAsync(this.userManager, cuenta));

            return Unit.Value;
        }
    }
}
