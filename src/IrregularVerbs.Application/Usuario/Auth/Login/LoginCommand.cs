using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Behaviours.LogPerformance;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    [LogPerformanceExcludeContent]
    public sealed record LoginCommand(string Email, string Password, bool RememberMe) : ICommand<LoginResult>;

    /// <param name="CuentaInactiva">
    /// La contraseña es correcta pero la cuenta está inactiva (<see cref="Domain.Usuario.Usuario.Activa"/>): no entra y se le
    /// dice que está inactiva. Con una contraseña incorrecta nunca se informa (RN6 de E01-HU01).
    /// </param>
    /// <param name="TokenCorreoSinConfirmar">
    /// Si la contraseña es correcta pero la cuenta todavía no ha confirmado su email, token para la página
    /// "Confirma tu correo electrónico" (<see cref="Registration.TokenCorreoSinConfirmar"/>).
    /// </param>
    /// <param name="TokenCambioPassword">
    /// Si la contraseña es correcta pero el Administrador ha exigido cambiarla, token para la página "Cambia tu contraseña"
    /// (<see cref="Registration.TokenCambioPassword"/>). La sesión no se inicia hasta elegir una contraseña nueva.
    /// </param>
    public sealed record LoginResult(
        bool Succeeded, bool RequiresTwoFactor, bool IsLockedOut, string? TokenCorreoSinConfirmar = null, string? TokenCambioPassword = null,
        bool CuentaInactiva = false);

    public sealed class LoginHandler(
        SignInManager<Domain.Usuario.Usuario> signInManager,
        UserManager<Domain.Usuario.Usuario> userManager,
        TokenCorreoSinConfirmar tokenCorreoSinConfirmar,
        TokenCambioPassword tokenCambioPassword,
        IOptions<AutenticacionSettings> autenticacionSettings)
        : IRequestHandler<LoginCommand, LoginResult>
    {
        private static readonly LoginResult AccesoNoValido = new(false, false, false);

        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // Sin usuarios locales (Autenticacion:LocalUsers = false) no se acepta usuario y contraseña.
            if (!autenticacionSettings.Value.LocalUsers)
            {
                return AccesoNoValido;
            }

            // El correo se compara sin espacios al principio ni al final (R9); Identity ya ignora las mayúsculas.
            var cuenta = await userManager.FindByNameAsync(request.Email.Trim());
            if (cuenta is null)
            {
                return AccesoNoValido;
            }

            // RN6: lo que impide entrar (inactiva, sin confirmar, bloqueo) solo se muestra con la contraseña correcta. Con una
            // incorrecta, siempre el acceso no válido; el intento cuenta para el bloqueo salvo que la cuenta ya esté bloqueada.
            if (!await userManager.CheckPasswordAsync(cuenta, request.Password))
            {
                if (!await userManager.IsLockedOutAsync(cuenta))
                {
                    await userManager.AccessFailedAsync(cuenta);
                }

                return AccesoNoValido;
            }

            // Con la contraseña correcta y varias situaciones a la vez, solo la primera: inactiva, sin confirmar, bloqueada.
            if (!cuenta.Activa)
            {
                return new LoginResult(false, false, false, CuentaInactiva: true);
            }

            if (autenticacionSettings.Value.ExigeConfirmarEmail && !await userManager.IsEmailConfirmedAsync(cuenta))
            {
                return new LoginResult(false, false, false, tokenCorreoSinConfirmar.Emitir(await userManager.GetUserIdAsync(cuenta)));
            }

            if (await userManager.IsLockedOutAsync(cuenta))
            {
                return new LoginResult(false, false, true);
            }

            // Cambio de contraseña exigido por el Administrador: la contraseña es correcta, pero la sesión no se inicia.
            if (cuenta.DebeCambiarPassword)
            {
                await userManager.ResetAccessFailedCountAsync(cuenta);
                return new LoginResult(false, false, false, TokenCambioPassword: tokenCambioPassword.Emitir(await userManager.GetUserIdAsync(cuenta)));
            }

            // Inicia la sesión (o pide el segundo factor). Reinicia el recuento de intentos fallidos al acertar.
            var result = await signInManager.PasswordSignInAsync(cuenta, request.Password, request.RememberMe, lockoutOnFailure: true);

            return new LoginResult(result.Succeeded, result.RequiresTwoFactor, result.IsLockedOut);
        }
    }
}
