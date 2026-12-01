using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record LoginCommand(string Email, string Password, bool RememberMe) : ICommand<LoginResult>;

    /// <param name="TokenCorreoSinConfirmar">
    /// Si la contraseña es correcta pero la cuenta todavía no ha confirmado su email, token para la página
    /// "Confirma tu correo electrónico" (<see cref="Registration.TokenCorreoSinConfirmar"/>).
    /// </param>
    /// <param name="TokenCambioPassword">
    /// Si la contraseña es correcta pero el Administrador ha exigido cambiarla, token para la página "Cambia tu contraseña"
    /// (<see cref="Registration.TokenCambioPassword"/>). La sesión no se inicia hasta elegir una contraseña nueva.
    /// </param>
    public sealed record LoginResult(
        bool Succeeded, bool RequiresTwoFactor, bool IsLockedOut, string? TokenCorreoSinConfirmar = null, string? TokenCambioPassword = null);

    public sealed class LoginHandler(
        SignInManager<Domain.Usuario.Usuario> signInManager,
        UserManager<Domain.Usuario.Usuario> userManager,
        TokenCorreoSinConfirmar tokenCorreoSinConfirmar,
        TokenCambioPassword tokenCambioPassword,
        IOptions<AutenticacionSettings> autenticacionSettings)
        : IRequestHandler<LoginCommand, LoginResult>
    {
        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // Sin usuarios locales (Autenticacion:LocalUsers = false) no se acepta usuario y contraseña.
            if (!autenticacionSettings.Value.LocalUsers)
            {
                return new LoginResult(false, false, false);
            }

            // Cambio de contraseña exigido por el Administrador: se comprueba la contraseña sin iniciar la sesión.
            var cuenta = await userManager.FindByNameAsync(request.Email);
            if (cuenta is { DebeCambiarPassword: true })
            {
                var comprobacion = await signInManager.CheckPasswordSignInAsync(cuenta, request.Password, lockoutOnFailure: true);

                if (comprobacion.Succeeded)
                {
                    return new LoginResult(false, false, false, TokenCambioPassword: tokenCambioPassword.Emitir(await userManager.GetUserIdAsync(cuenta)));
                }

                if (!comprobacion.IsNotAllowed)
                {
                    return new LoginResult(false, false, comprobacion.IsLockedOut);
                }
            }

            // Los intentos fallidos cuentan para el bloqueo temporal de la cuenta (Autenticacion:Bloqueo).
            var result = await signInManager.PasswordSignInAsync(
                request.Email, request.Password, request.RememberMe, lockoutOnFailure: true);

            if (result.IsNotAllowed)
            {
                return await TratarNoPermitidoAsync(request);
            }

            return new LoginResult(result.Succeeded, result.RequiresTwoFactor, result.IsLockedOut);
        }

        /// <summary>
        /// Identity rechaza la cuenta sin confirmar antes de comprobar la contraseña. Para no revelar qué cuentas existen, solo
        /// se lleva a la página de confirmación si la contraseña es correcta; si no, el intento cuenta como fallido.
        /// </summary>
        private async Task<LoginResult> TratarNoPermitidoAsync(LoginCommand request)
        {
            var user = await userManager.FindByNameAsync(request.Email);
            if (user is null || await userManager.IsEmailConfirmedAsync(user))
            {
                return new LoginResult(false, false, false);
            }

            if (await userManager.IsLockedOutAsync(user))
            {
                return new LoginResult(false, false, true);
            }

            if (await userManager.CheckPasswordAsync(user, request.Password))
            {
                await userManager.ResetAccessFailedCountAsync(user);
                return new LoginResult(false, false, false, tokenCorreoSinConfirmar.Emitir(await userManager.GetUserIdAsync(user)));
            }

            await userManager.AccessFailedAsync(user);

            return new LoginResult(false, false, await userManager.IsLockedOutAsync(user));
        }
    }
}
