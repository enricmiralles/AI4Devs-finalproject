using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePassword
{
    /// <summary>
    /// Cambio de contraseña exigido por el Administrador (<see cref="Domain.Usuario.Usuario.DebeCambiarPassword"/>). La
    /// persona llega con el token que emite el inicio de sesión tras comprobar su contraseña actual. Al cambiarla se quita la
    /// exigencia y se inicia la sesión (o se pide la verificación en dos pasos, si la tiene activa).
    /// </summary>
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record CambiarPasswordObligatorioCommand(string? Token, string NuevaPassword, bool RememberMe) : ICommand<CambiarPasswordObligatorioResult>;

    /// <param name="TokenValido">False si el token no es válido, ha caducado o la cuenta ya no tiene que cambiar la contraseña.</param>
    /// <param name="Errores">Motivos por los que la contraseña nueva no se acepta (reglas de contraseña).</param>
    /// <param name="MismaPassword">La contraseña nueva es igual a la actual (por ejemplo, la que llegó por correo).</param>
    public sealed record CambiarPasswordObligatorioResult(
        bool TokenValido, bool Succeeded, IReadOnlyList<string> Errores, bool RequiresTwoFactor = false, bool IsLockedOut = false,
        bool MismaPassword = false);

    public sealed class CambiarPasswordObligatorioHandler(
        UserManager<Domain.Usuario.Usuario> userManager,
        SignInManager<Domain.Usuario.Usuario> signInManager,
        TokenCambioPassword tokenCambioPassword)
        : IRequestHandler<CambiarPasswordObligatorioCommand, CambiarPasswordObligatorioResult>
    {
        public async Task<CambiarPasswordObligatorioResult> Handle(CambiarPasswordObligatorioCommand request, CancellationToken cancellationToken)
        {
            string? userId = tokenCambioPassword.Leer(request.Token);
            var user = userId is null ? null : await userManager.FindByIdAsync(userId);

            if (user is null || !user.DebeCambiarPassword)
            {
                return new CambiarPasswordObligatorioResult(false, false, []);
            }

            // Tiene que ser una contraseña nueva: no vale repetir la actual (la que asignó o envió el Administrador).
            if (await userManager.CheckPasswordAsync(user, request.NuevaPassword))
            {
                return new CambiarPasswordObligatorioResult(true, false, [], MismaPassword: true);
            }

            // El restablecimiento aplica las reglas de contraseña y renueva el sello de seguridad.
            var restablecimiento = await userManager.ResetPasswordAsync(
                user, await userManager.GeneratePasswordResetTokenAsync(user), request.NuevaPassword);

            if (!restablecimiento.Succeeded)
            {
                return new CambiarPasswordObligatorioResult(true, false, restablecimiento.Errors.Select(e => e.Description).ToArray());
            }

            user.PasswordCambiada();
            await userManager.UpdateAsync(user);

            var inicio = await signInManager.PasswordSignInAsync(user, request.NuevaPassword, request.RememberMe, lockoutOnFailure: false);

            return new CambiarPasswordObligatorioResult(true, inicio.Succeeded, [], inicio.RequiresTwoFactor, inicio.IsLockedOut);
        }
    }
}
