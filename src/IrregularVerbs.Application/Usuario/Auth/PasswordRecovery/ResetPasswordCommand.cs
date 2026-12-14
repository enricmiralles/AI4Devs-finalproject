using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using IrregularVerbs.Application.Behaviours.LogPerformance;

namespace IrregularVerbs.Application.Usuario.Auth.PasswordRecovery
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    [LogPerformanceExcludeContent]
    public sealed record ResetPasswordCommand(string Email, string Code, string Password) : ICommand<ResetPasswordResult>;

    /// <param name="EnlaceValido">
    /// El enlace sirve para esa cuenta. Es <c>false</c> si ya se usó, caducó, se invalidó por otro cambio de contraseña o de
    /// correo o la cuenta no existe: no se distingue, para no revelar si el correo tiene cuenta (E01-HU04, CA5, CA9).
    /// </param>
    /// <param name="Succeeded">Con un enlace válido, la contraseña nueva se ha fijado.</param>
    /// <param name="Errors">Con un enlace válido, los motivos por los que se rechaza la contraseña.</param>
    public sealed record ResetPasswordResult(bool EnlaceValido, bool Succeeded, IReadOnlyList<string> Errors);

    public sealed class ResetPasswordHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<ResetPasswordCommand, ResetPasswordResult>
    {
        public async Task<ResetPasswordResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            // El enlace se comprueba antes de cambiar nada: así un enlace no válido se distingue de una contraseña rechazada.
            if (user is null
                || !await userManager.VerifyUserTokenAsync(
                    user, userManager.Options.Tokens.PasswordResetTokenProvider, UserManager<IrregularVerbs.Domain.Usuario.Usuario>.ResetPasswordTokenPurpose, request.Code))
            {
                return new ResetPasswordResult(false, false, []);
            }

            var result = await userManager.ResetPasswordAsync(user, request.Code, request.Password);

            // Solo con una contraseña nueva válida (si no, la marca y el bloqueo se mantienen).
            if (result.Succeeded)
            {
                // Quien recupera la contraseña ya la ha elegido él: no hace falta que la cambie al entrar (RN3). No se toca Activa (RN4).
                user.PasswordCambiada();
                result = await userManager.UpdateAsync(user);
            }

            // La persona entra enseguida (E01-HU02, R8).
            if (result.Succeeded)
            {
                result = await LevantarBloqueo.AplicarAsync(userManager, user);
            }

            // El enlace ya no está vigente (el sello ha cambiado): se puede pedir otro al momento (R9).
            if (result.Succeeded)
            {
                await EnlaceRecuperacionVigente.BorrarAsync(userManager, user);
            }

            return new ResetPasswordResult(true, result.Succeeded, result.Errors.Select(e => e.Description).ToArray());
        }
    }
}
