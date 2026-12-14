using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Restablece la contraseña de una cuenta con una aleatoria que se envía por correo a la persona, que tendrá que
    /// cambiarla en su próximo inicio de sesión. La contraseña anterior deja de servir y se cierran sus sesiones abiertas. Si
    /// la cuenta no tenía contraseña (solo entraba con un proveedor externo), se le añade. Requiere usuarios locales y un
    /// proveedor de correo real.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class RestablecerPasswordUsuarioCommand : IRequest<Unit>
    {
        public RestablecerPasswordUsuarioCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class RestablecerPasswordUsuarioCommandHandler : IRequestHandler<RestablecerPasswordUsuarioCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;
        private readonly AutenticacionSettings autenticacionSettings;
        private readonly GeneradorPassword generadorPassword;
        private readonly ICorreoCredenciales correoCredenciales;
        private readonly ILogger<RestablecerPasswordUsuarioCommandHandler> logger;

        public RestablecerPasswordUsuarioCommandHandler(
            UserManager<UsuarioDominio> userManager,
            ICurrentUser currentUser,
            IOptions<AutenticacionSettings> autenticacionSettings,
            GeneradorPassword generadorPassword,
            ICorreoCredenciales correoCredenciales,
            ILogger<RestablecerPasswordUsuarioCommandHandler> logger)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
            this.autenticacionSettings = autenticacionSettings.Value;
            this.generadorPassword = generadorPassword;
            this.correoCredenciales = correoCredenciales;
            this.logger = logger;
        }

        public async Task<Unit> Handle(RestablecerPasswordUsuarioCommand request, CancellationToken cancellationToken)
        {
            // E01-HU15 RN6: el Administrador cambia su contraseña desde «Mi cuenta».
            await CuentaAdministrada.RechazarCuentaPropiaAsync(this.currentUser, request.IdUsuario, cancellationToken);

            if (!this.autenticacionSettings.LocalUsers)
            {
                throw new ValidationException("UsuarioSinPasswordLocal", string.Empty, null);
            }

            if (!this.correoCredenciales.Disponible)
            {
                throw new ValidationException("UsuarioEnvioCorreoNoDisponible", string.Empty, null);
            }

            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);
            string email = cuenta.Email ?? string.Empty;
            string password = this.generadorPassword.Generar();

            // ResetPasswordAsync y AddPasswordAsync aplican las reglas de contraseña y renuevan el sello de seguridad.
            CuentaAdministrada.Comprobar(await this.userManager.HasPasswordAsync(cuenta)
                ? await this.userManager.ResetPasswordAsync(cuenta, await this.userManager.GeneratePasswordResetTokenAsync(cuenta), password)
                : await this.userManager.AddPasswordAsync(cuenta, password));

            // E01-HU15 RN8: la contraseña solo llega a ese buzón, así que quien entra con ella demuestra que el email es suyo.
            cuenta.EmailConfirmed = true;
            cuenta.ExigirCambioPassword();
            CuentaAdministrada.Comprobar(await this.userManager.UpdateAsync(cuenta));
            CuentaAdministrada.Comprobar(await this.userManager.UpdateSecurityStampAsync(cuenta));

            // Con una contraseña nueva la persona debe poder entrar enseguida, aunque la cuenta estuviera bloqueada (E01-HU02, R8).
            CuentaAdministrada.Comprobar(await LevantarBloqueo.AplicarAsync(this.userManager, cuenta));

            // Dentro de la transacción: si el correo falla (E01-HU15 R9), la contraseña anterior se conserva y el Administrador
            // ve un error entendible.
            await CorreoCuenta.EnviarAsync(
                this.logger,
                email,
                () => this.correoCredenciales.EnviarPasswordRestablecidaAsync(
                    email, NombrePersona.Mostrar(cuenta.Nombre, cuenta.Apellidos, email), password, cancellationToken),
                "UsuarioPasswordCorreoNoEnviado");

            return Unit.Value;
        }
    }
}
